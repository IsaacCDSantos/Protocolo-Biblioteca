using System.Text;
using ProtocoloBiblioteca.Mapa;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
using UnityEngine.InputSystem;
#endif

namespace ProtocoloBiblioteca.Itens
{
    /// <summary>
    /// HUD do inventário (canto superior direito) + aviso curto no topo da tela.
    /// Cria a si mesmo automaticamente ao rodar o jogo: não precisa arrastar nada para a cena.
    /// Só aparece em cenas que têm o personagem (script Movimento); some no menu principal.
    /// </summary>
    public class HUDInventario : MonoBehaviour
    {
        private static HUDInventario instancia;

        private GameObject painel;
        private RectTransform painelRect;
        private TextMeshProUGUI lista;
        private CanvasGroup avisoGrupo;
        private TextMeshProUGUI avisoTexto;
        private RectTransform avisoRect;
        private float avisoAte;
        private GameObject dica;
        private bool aberto;      // começa fechado; I ou Tab abre/fecha
        private bool temJogador;

        private const float DuracaoAviso = 2.5f;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reiniciar() { instancia = null; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Criar()
        {
            if (instancia != null) return;
            GameObject go = new GameObject("HUDInventario");
            DontDestroyOnLoad(go);
            instancia = go.AddComponent<HUDInventario>();
        }

        private void Awake()
        {
            Construir();
            Inventario.Mudou += Atualizar;
            Inventario.Aviso += MostrarAviso;
            SceneManager.sceneLoaded += AoCarregarCena;
            Atualizar();
            AtualizarVisibilidade();
        }

        private void OnDestroy()
        {
            Inventario.Mudou -= Atualizar;
            Inventario.Aviso -= MostrarAviso;
            SceneManager.sceneLoaded -= AoCarregarCena;
        }

        private void AoCarregarCena(Scene cena, LoadSceneMode modo) { AtualizarVisibilidade(); }

        private void AtualizarVisibilidade()
        {
            temJogador = FindAnyObjectByType<Movimento>() != null;
            painel.SetActive(temJogador && aberto);
            dica.SetActive(temJogador && !aberto);
            if (!temJogador) avisoGrupo.alpha = 0f;
        }

        private static bool ApertouAbrir()
        {
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
            Keyboard k = Keyboard.current;
            return k != null && (k.iKey.wasPressedThisFrame || k.tabKey.wasPressedThisFrame);
#else
            return Input.GetKeyDown(KeyCode.I) || Input.GetKeyDown(KeyCode.Tab);
#endif
        }

        private void Update()
        {
            // Com terminal/câmera dos puzzles abertos, I e Tab são letras digitadas, não atalhos.
            if (temJogador && !HUDMapa.Aberto && !ProtocoloBiblioteca.Puzzles.EstadoPuzzles.TelaAberta && ApertouAbrir())
            {
                aberto = !aberto;
                AtualizarVisibilidade();
            }

            if (avisoGrupo.alpha <= 0f) return;
            float restante = avisoAte - Time.unscaledTime;
            avisoGrupo.alpha = Mathf.Clamp01(restante / 0.4f); // some suavemente no final
        }

        // ---------- Conteúdo ----------

        private void Atualizar()
        {
            StringBuilder sb = new StringBuilder();
            if (Inventario.Itens.Count == 0)
            {
                sb.Append("<color=#8A8F99><i>vazio</i></color>");
            }
            else
            {
                foreach (Item item in Inventario.Itens)
                    sb.Append("<color=#F2C442>-</color> ").Append(item.nome).Append('\n');
            }
            lista.text = sb.ToString().TrimEnd('\n');

            float altura = 58f + lista.GetPreferredValues(260f, 0f).y;
            painelRect.sizeDelta = new Vector2(300f, Mathf.Max(96f, altura));
        }

        private void MostrarAviso(string texto)
        {
            if (!temJogador) return;
            avisoTexto.text = texto;
            avisoRect.sizeDelta = new Vector2(Mathf.Clamp(avisoTexto.GetPreferredValues().x + 48f, 260f, 900f), 54f);
            avisoGrupo.alpha = 1f;
            avisoAte = Time.unscaledTime + DuracaoAviso;
        }

        // ---------- Construção da interface (feita por código) ----------

        private void Construir()
        {
            GameObject canvasGo = new GameObject("CanvasInventario", typeof(Canvas), typeof(CanvasScaler));
            canvasGo.transform.SetParent(transform, false);
            Canvas canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 40;
            CanvasScaler scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            // Painel do inventário
            painel = Caixa("PainelInventario", canvasGo.transform, new Color(0.06f, 0.07f, 0.1f, 0.82f));
            painelRect = painel.GetComponent<RectTransform>();
            painelRect.anchorMin = painelRect.anchorMax = painelRect.pivot = new Vector2(1f, 1f);
            painelRect.anchoredPosition = new Vector2(-24f, -24f);
            painelRect.sizeDelta = new Vector2(300f, 96f);

            TextMeshProUGUI titulo = Texto("Titulo", painel.transform, 22f, FontStyles.Bold);
            titulo.text = "INVENTÁRIO";
            titulo.color = new Color(0.5f, 0.84f, 1f);
            Ancorar(titulo.rectTransform, new Vector2(20f, -14f), 30f);

            lista = Texto("Itens", painel.transform, 22f, FontStyles.Normal);
            lista.color = Color.white;
            RectTransform lr = lista.rectTransform;
            lr.anchorMin = new Vector2(0f, 0f);
            lr.anchorMax = new Vector2(1f, 1f);
            lr.pivot = new Vector2(0f, 1f);
            lr.offsetMin = new Vector2(20f, 12f);
            lr.offsetMax = new Vector2(-20f, -48f);

            // Dica quando o inventário está fechado
            dica = Caixa("DicaInventario", canvasGo.transform, new Color(0.06f, 0.07f, 0.1f, 0.7f));
            RectTransform dr = dica.GetComponent<RectTransform>();
            dr.anchorMin = dr.anchorMax = dr.pivot = new Vector2(1f, 1f);
            dr.anchoredPosition = new Vector2(-24f, -24f);
            dr.sizeDelta = new Vector2(230f, 44f);
            TextMeshProUGUI dt = Texto("Texto", dica.transform, 20f, FontStyles.Normal);
            dt.text = "<color=#7FD6FF>[I]</color> Inventário";
            dt.alignment = TextAlignmentOptions.Center;
            RectTransform dtr = dt.rectTransform;
            dtr.anchorMin = Vector2.zero;
            dtr.anchorMax = Vector2.one;
            dtr.offsetMin = dtr.offsetMax = Vector2.zero;

            // Aviso temporário
            GameObject aviso = Caixa("Aviso", canvasGo.transform, new Color(0.06f, 0.07f, 0.1f, 0.9f));
            avisoRect = aviso.GetComponent<RectTransform>();
            avisoRect.anchorMin = avisoRect.anchorMax = avisoRect.pivot = new Vector2(0.5f, 1f);
            avisoRect.anchoredPosition = new Vector2(0f, -40f);
            avisoRect.sizeDelta = new Vector2(400f, 54f);
            avisoGrupo = aviso.AddComponent<CanvasGroup>();
            avisoGrupo.alpha = 0f;
            avisoGrupo.blocksRaycasts = false;

            avisoTexto = Texto("Texto", aviso.transform, 24f, FontStyles.Normal);
            avisoTexto.alignment = TextAlignmentOptions.Center;
            RectTransform ar = avisoTexto.rectTransform;
            ar.anchorMin = Vector2.zero;
            ar.anchorMax = Vector2.one;
            ar.offsetMin = ar.offsetMax = Vector2.zero;
        }

        private static GameObject Caixa(string nome, Transform pai, Color cor)
        {
            GameObject go = new GameObject(nome, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(pai, false);
            Image img = go.GetComponent<Image>();
            img.color = cor;
            img.raycastTarget = false;
            return go;
        }

        private static TextMeshProUGUI Texto(string nome, Transform pai, float tamanho, FontStyles estilo)
        {
            GameObject go = new GameObject(nome, typeof(RectTransform));
            go.transform.SetParent(pai, false);
            TextMeshProUGUI t = go.AddComponent<TextMeshProUGUI>();
            t.fontSize = tamanho;
            t.fontStyle = estilo;
            t.raycastTarget = false;
            t.richText = true;
            return t;
        }

        private static void Ancorar(RectTransform r, Vector2 posicao, float altura)
        {
            r.anchorMin = new Vector2(0f, 1f);
            r.anchorMax = new Vector2(1f, 1f);
            r.pivot = new Vector2(0f, 1f);
            r.anchoredPosition = posicao;
            r.sizeDelta = new Vector2(-40f, altura);
        }
    }
}
