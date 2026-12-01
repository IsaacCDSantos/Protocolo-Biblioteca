using System.Collections;
using ProtocoloBiblioteca.Dialogos;
using ProtocoloBiblioteca.Mapa;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using ProtocoloBiblioteca.Efeitos;

namespace ProtocoloBiblioteca.Transicao
{
    /// <summary>
    /// Fade, carregamento assíncrono de cenas e indicação "[E] ..." próxima ao personagem.
    /// É criado automaticamente na primeira vez que uma porta o usa (não precisa estar em nenhuma cena)
    /// e persiste entre cenas. Não altera o script Movimento: apenas o desativa durante a transição.
    /// </summary>
    public class GerenciadorDeTransicao : MonoBehaviour
    {
        private const float DuracaoFade = 0.45f;
        private const float AlturaPrompt = 1.0f; // unidades acima do centro do personagem
        private static readonly int MovendoHash = Animator.StringToHash("Movendo");

        private static GerenciadorDeTransicao instancia;

        /// <summary>True enquanto uma transição está em andamento (bloqueia interações repetidas).</summary>
        public static bool Ocupado { get; private set; }

        private Image imagemFade;
        private GameObject promptObjeto;
        private RectTransform promptRect;
        private TextMeshProUGUI promptTexto;
        private MonoBehaviour donoDoPrompt;
        private Transform alvoDoPrompt;

        // ---------- Inicialização ----------

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ReiniciarEstadoEstatico()
        {
            instancia = null;
            Ocupado = false;
        }

        private static GerenciadorDeTransicao Garantir()
        {
            if (instancia != null) return instancia;

            GameObject go = new GameObject("GerenciadorDeTransicao");
            DontDestroyOnLoad(go);
            instancia = go.AddComponent<GerenciadorDeTransicao>();
            return instancia;
        }

        private void Awake()
        {
            ConstruirInterface();
        }

        private void ConstruirInterface()
        {
            GameObject canvasGo = new GameObject("CanvasTransicao", typeof(Canvas), typeof(CanvasScaler));
            canvasGo.transform.SetParent(transform, false);

            Canvas canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 32000;

            CanvasScaler scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            // Indicação discreta "[E] ..."
            promptObjeto = new GameObject("Prompt", typeof(RectTransform), typeof(Image));
            promptObjeto.transform.SetParent(canvasGo.transform, false);
            promptRect = (RectTransform)promptObjeto.transform;
            promptRect.sizeDelta = new Vector2(190f, 44f);
            promptRect.pivot = new Vector2(0.5f, 0f);
            Image fundoPrompt = promptObjeto.GetComponent<Image>();
            fundoPrompt.color = new Color(0f, 0f, 0f, 0.6f);
            fundoPrompt.raycastTarget = false;

            GameObject textoGo = new GameObject("Texto", typeof(RectTransform));
            textoGo.transform.SetParent(promptObjeto.transform, false);
            RectTransform textoRect = (RectTransform)textoGo.transform;
            textoRect.anchorMin = Vector2.zero;
            textoRect.anchorMax = Vector2.one;
            textoRect.offsetMin = Vector2.zero;
            textoRect.offsetMax = Vector2.zero;
            promptTexto = textoGo.AddComponent<TextMeshProUGUI>();
            promptTexto.alignment = TextAlignmentOptions.Center;
            promptTexto.fontSize = 24f;
            promptTexto.fontStyle = FontStyles.Bold;
            promptTexto.color = new Color(0.9f, 0.96f, 1f, 1f);
            promptTexto.raycastTarget = false;
            promptObjeto.SetActive(false);

            // Fade (por último = por cima de tudo)
            GameObject fadeGo = new GameObject("Fade", typeof(RectTransform), typeof(Image));
            fadeGo.transform.SetParent(canvasGo.transform, false);
            RectTransform fadeRect = (RectTransform)fadeGo.transform;
            fadeRect.anchorMin = Vector2.zero;
            fadeRect.anchorMax = Vector2.one;
            fadeRect.offsetMin = Vector2.zero;
            fadeRect.offsetMax = Vector2.zero;
            imagemFade = fadeGo.GetComponent<Image>();
            imagemFade.color = new Color(0f, 0f, 0f, 0f);
            imagemFade.raycastTarget = false;
        }

        // ---------- Indicação de interação ----------

        public static void MostrarPrompt(MonoBehaviour dono, string texto, Transform alvo)
        {
            GerenciadorDeTransicao g = Garantir();
            if (Ocupado || SistemaDialogo.Ocupado || HUDMapa.Aberto) return;

            g.donoDoPrompt = dono;
            g.alvoDoPrompt = alvo;
            g.promptTexto.text = texto.Replace("[E]", "<color=#7FD6FF>[E]</color>");
            g.promptRect.sizeDelta = new Vector2(Mathf.Clamp(g.promptTexto.GetPreferredValues().x + 28f, 190f, 500f), 44f);
            g.promptObjeto.SetActive(true);
            g.PosicionarPrompt();
        }

        public static void EsconderPrompt(MonoBehaviour dono)
        {
            if (instancia == null || instancia.donoDoPrompt != dono) return;
            instancia.EsconderPromptInterno();
        }

        private void EsconderPromptInterno()
        {
            donoDoPrompt = null;
            alvoDoPrompt = null;
            if (promptObjeto != null) promptObjeto.SetActive(false);
        }

        private void LateUpdate()
        {
            if (SistemaDialogo.Ocupado || HUDMapa.Aberto) EsconderPromptInterno();
            PosicionarPrompt();
        }

        private void PosicionarPrompt()
        {
            if (promptObjeto == null || !promptObjeto.activeSelf) return;

            Camera cam = Camera.main;
            if (alvoDoPrompt == null || cam == null)
            {
                EsconderPromptInterno();
                return;
            }

            Vector3 mundo = alvoDoPrompt.position + Vector3.up * AlturaPrompt;
            Vector3 tela = cam.WorldToScreenPoint(mundo);
            promptRect.position = new Vector3(tela.x, tela.y, 0f);
        }

        // ---------- Transição ----------

        public static void IrParaCena(string cena, string idPontoDestino)
        {
            GerenciadorDeTransicao g = Garantir();
            if (Ocupado) return;

            if (string.IsNullOrEmpty(cena) || !Application.CanStreamedLevelBeLoaded(cena))
            {
                Debug.LogError("[Transicao] A cena '" + cena + "' não está no Build Settings. Transição cancelada.");
                return;
            }

            g.StartCoroutine(g.ExecutarTransicao(cena, idPontoDestino));
        }

        private IEnumerator ExecutarTransicao(string cena, string idPontoDestino)
        {
            Ocupado = true;
            Sons.Tocar(Som.PortaAbrir);
            EsconderPromptInterno();

            Movimento jogadorAtual = FindFirstObjectByType<Movimento>();
            TravarJogador(jogadorAtual, true);

            yield return Fade(1f);

            AsyncOperation operacao = SceneManager.LoadSceneAsync(cena);
            if (operacao == null)
            {
                Debug.LogError("[Transicao] Falha ao iniciar o carregamento da cena '" + cena + "'.");
                yield return Fade(0f);
                TravarJogador(jogadorAtual, false);
                Ocupado = false;
                yield break;
            }

            while (!operacao.isDone) yield return null;

            // Localiza o personagem da nova cena (aguarda até 3 frames, por segurança).
            Movimento jogador = null;
            for (int i = 0; i < 3 && jogador == null; i++)
            {
                jogador = FindFirstObjectByType<Movimento>();
                if (jogador == null) yield return null;
            }

            if (jogador != null)
            {
                TravarJogador(jogador, true);
                PosicionarJogador(jogador, idPontoDestino);
            }
            else
            {
                Debug.LogWarning("[Transicao] Nenhum personagem (Movimento) encontrado na cena '" + cena + "'.");
            }

            yield return new WaitForFixedUpdate();
            yield return Fade(0f);

            TravarJogador(jogador, false);
            Ocupado = false;
        }

        private static void PosicionarJogador(Movimento jogador, string idPonto)
        {
            PontoDeEntrada ponto = PontoDeEntrada.Encontrar(idPonto);
            if (ponto == null)
            {
                Debug.LogWarning("[Transicao] PontoDeEntrada '" + idPonto + "' não encontrado. O personagem ficou na posição da cena.");
                return;
            }

            Vector3 destino = ponto.transform.position;
            destino.z = jogador.transform.position.z;
            jogador.transform.position = destino;

            Rigidbody2D rb = jogador.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.position = destino;
                rb.linearVelocity = Vector2.zero;
            }
            Physics2D.SyncTransforms();
        }

        /// <summary>Liga/desliga a movimentação sem modificar o script Movimento.</summary>
        private static void TravarJogador(Movimento jogador, bool travar)
        {
            if (jogador == null) return;

            jogador.enabled = !travar;
            if (!travar) return;

            Rigidbody2D rb = jogador.GetComponent<Rigidbody2D>();
            if (rb != null) rb.linearVelocity = Vector2.zero;

            Animator anim = jogador.GetComponent<Animator>();
            if (anim != null) anim.SetBool(MovendoHash, false);
        }

        private IEnumerator Fade(float alvo)
        {
            float inicio = imagemFade.color.a;
            float t = 0f;
            while (t < DuracaoFade)
            {
                t += Time.unscaledDeltaTime;
                DefinirAlfa(Mathf.Lerp(inicio, alvo, Mathf.SmoothStep(0f, 1f, t / DuracaoFade)));
                yield return null;
            }
            DefinirAlfa(alvo);
        }

        private void DefinirAlfa(float a)
        {
            Color c = imagemFade.color;
            c.a = a;
            imagemFade.color = c;
        }
    }
}
