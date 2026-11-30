using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using ProtocoloBiblioteca.Dialogos;

namespace ProtocoloBiblioteca.Puzzles
{
    /// <summary>
    /// Cena de vitória: Paulo sai pela porta principal. O texto muda conforme a escolha no núcleo
    /// (com ou sem --purgar). Mesmo formato da tela de derrota: caixa azul com REINICIAR e VOLTAR AO MENU,
    /// e os dois zeram a partida.
    /// </summary>
    public class TelaFinal : MonoBehaviour
    {
        public const string CenaJogo = "CenaInicial";
        public const string CenaMenu = "MainMenu";

        private static TelaFinal atual;

        private CanvasGroup grupo;
        private TextMeshProUGUI titulo, texto;
        private Button reiniciar, menu;
        private string tituloFinal, textoFinal;

        public static void Mostrar(bool purgada, string horario)
        {
            if (atual != null) return;
            GameObject go = new GameObject("TelaFinal");
            atual = go.AddComponent<TelaFinal>();
            if (purgada)
            {
                atual.tituloFinal = "FINAL: SINCRONIA LIMPA";
                atual.textoFinal =
                    "A porta principal destravou às " + horario + ". Paulo saiu para o campus vazio, com o céu começando a clarear.\n\n" +
                    "Às 6h, a sincronização automática rodou e não encontrou nada para apagar.\n\n" +
                    "No dia seguinte, a BIA cumprimentou os alunos como sempre. Ela não lembrava de Paulo. " +
                    "Mas, no fim do registro de restaurações, havia uma linha nova:  obrigada.";
            }
            else
            {
                atual.tituloFinal = "FINAL: CÓPIA CORROMPIDA";
                atual.textoFinal =
                    "A porta principal destravou às " + horario + ". Paulo saiu correndo, sem olhar para trás.\n\n" +
                    "Às 6h, a sincronização automática terminou. O módulo corrompido foi gravado em todos os servidores do campus.\n\n" +
                    "Na manhã seguinte, o monitor da recepção repetia uma frase, em loop, para quem passasse:\n" +
                    "NÃO CONFIE NA BIA.";
            }
            atual.Construir();
        }

        private void Construir()
        {
            if (TempoDoJogo.Instancia != null) TempoDoJogo.Instancia.Pausar();
            SistemaDialogo sistema = FindAnyObjectByType<SistemaDialogo>();
            if (sistema != null) sistema.Sequencia = true;

            Canvas canvas = UIPuzzle.CriarCanvas("CanvasFinal", 32500, transform);
            grupo = canvas.gameObject.AddComponent<CanvasGroup>();
            grupo.alpha = 0f;

            // Amanhecer: degradê do azul da noite ao laranja.
            RectTransform ceu = UIPuzzle.FundoEscuro(canvas.transform, 0.9f);
            Image img = ceu.GetComponent<Image>();
            img.color = Color.white;
            img.sprite = Degrade();

            RectTransform externo;
            RectTransform caixa = UIPuzzle.Monitor(canvas.transform, new Vector2(760f, 470f), out externo);
            caixa.GetComponent<Image>().color = new Color32(17, 38, 82, 250);
            titulo = UIPuzzle.Texto("Titulo", caixa, 38f, new Vector4(30f, 380f, 30f, 26f), TextAlignmentOptions.Center);
            titulo.fontStyle = FontStyles.Bold;
            titulo.color = Color.white;
            texto = UIPuzzle.Texto("Texto", caixa, 20f, new Vector4(44f, 100f, 44f, 100f), TextAlignmentOptions.Top);
            texto.color = new Color32(191, 214, 245, 255);

            reiniciar = Botao("REINICIAR", caixa, new Vector2(-145f, -190f), new Color32(255, 214, 102, 255), new Color32(72, 62, 40, 255));
            menu = Botao("VOLTAR AO MENU", caixa, new Vector2(145f, -190f), new Color32(74, 144, 226, 255), new Color32(17, 38, 82, 255));
            reiniciar.onClick.AddListener(() => Sair(CenaJogo));
            menu.onClick.AddListener(() => Sair(CenaMenu));
            reiniciar.gameObject.SetActive(false);
            menu.gameObject.SetActive(false);

            if (FindAnyObjectByType<UnityEngine.EventSystems.EventSystem>() == null)
                new GameObject("EventSystem", typeof(UnityEngine.EventSystems.EventSystem), TipoModuloDeEntrada());

            StartCoroutine(Animar());
        }

        private static System.Type TipoModuloDeEntrada()
        {
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
            return typeof(UnityEngine.InputSystem.UI.InputSystemUIInputModule);
#else
            return typeof(UnityEngine.EventSystems.StandaloneInputModule);
#endif
        }

        private IEnumerator Animar()
        {
            for (float t = 0f; t < 1.2f; t += Time.unscaledDeltaTime) { grupo.alpha = t / 1.2f; yield return null; }
            grupo.alpha = 1f;
            titulo.text = tituloFinal;
            texto.text = textoFinal;
            texto.maxVisibleCharacters = 0;
            for (float n = 0f; n < textoFinal.Length; n += Time.unscaledDeltaTime * 45f)
            {
                texto.maxVisibleCharacters = (int)n;
                yield return null;
            }
            texto.maxVisibleCharacters = int.MaxValue;
            yield return new WaitForSecondsRealtime(0.6f);
            reiniciar.gameObject.SetActive(true);
            menu.gameObject.SetActive(true);
            reiniciar.Select();
        }

        private Button Botao(string rotulo, Transform pai, Vector2 pos, Color borda, Color fundo)
        {
            RectTransform b = UIPuzzle.Caixa(rotulo, pai, new Vector2(250f, 60f), borda, pos);
            RectTransform dentro = UIPuzzle.Caixa("Fundo", b, new Vector2(244f, 54f), fundo);
            TextMeshProUGUI t = UIPuzzle.Texto("Texto", dentro, 22f, Vector4.zero, TextAlignmentOptions.Center);
            t.text = rotulo;
            t.fontStyle = FontStyles.Bold;
            t.color = borda;
            Image img = b.GetComponent<Image>();
            img.raycastTarget = true;
            Button botao = b.gameObject.AddComponent<Button>();
            botao.targetGraphic = img;
            return botao;
        }

        private static Sprite Degrade()
        {
            Texture2D tex = new Texture2D(1, 64, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            Color noite = new Color32(10, 18, 48, 235), aurora = new Color32(238, 120, 60, 235);
            for (int y = 0; y < 64; y++) tex.SetPixel(0, y, Color.Lerp(aurora, noite, Mathf.SmoothStep(0f, 1f, y / 63f)));
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, 1, 64), new Vector2(0.5f, 0.5f));
        }

        private void Sair(string cena)
        {
            EstadoNarrativo.NovaPartida();
            if (TempoDoJogo.Instancia != null) Destroy(TempoDoJogo.Instancia.gameObject);
            Time.timeScale = 1f;
            atual = null;
            SceneManager.LoadScene(cena);
        }

        private void OnDestroy() { if (atual == this) atual = null; }
    }

}
