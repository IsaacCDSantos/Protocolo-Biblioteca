using ProtocoloBiblioteca.Dialogos;
using ProtocoloBiblioteca.Transicao;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
using UnityEngine.InputSystem;
#endif

namespace ProtocoloBiblioteca.Mapa
{
    [DefaultExecutionOrder(-150)]
    public sealed class HUDMapa : MonoBehaviour
    {
        private const float MeiaLarguraMarcador = 64f;
        private const float AlturaAcimaDoPonto = 40f;
        private const float AlturaAbaixoDoPonto = 16f;

        public static bool Aberto { get; private set; }

        private Canvas canvas;
        private Texture2D planta;
        private RectTransform marcador;
        private bool salaMapeada;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reiniciar() => Aberto = false;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Criar()
        {
            GameObject objeto = new GameObject("HUDMapa");
            DontDestroyOnLoad(objeto);
            objeto.AddComponent<HUDMapa>();
        }

        private void Awake()
        {
            planta = Resources.Load<Texture2D>("Mapa/Terreo");
            Texture2D texturaMarcador = Resources.Load<Texture2D>("Mapa/Marcador");
            if (planta == null || texturaMarcador == null)
            {
                Debug.LogError("[Mapa] A planta do térreo ou o marcador não foi encontrado.");
                enabled = false;
                return;
            }

            ConstruirInterface(texturaMarcador);
            SceneManager.sceneLoaded += AoCarregarCena;
            AoCarregarCena(SceneManager.GetActiveScene(), LoadSceneMode.Single);
        }

        private void OnDestroy()
        {
            SceneManager.sceneLoaded -= AoCarregarCena;
            Aberto = false;
        }

        private void Update()
        {
            if (!salaMapeada || !ApertouM()) return;
            if (!Aberto && (SistemaDialogo.Ocupado || GerenciadorDeTransicao.Ocupado)) return;
            DefinirAberto(!Aberto);
        }

        private void AoCarregarCena(Scene cena, LoadSceneMode modo)
        {
            if (modo == LoadSceneMode.Additive) return;
            DefinirAberto(false);
            // Pontos de referência na arte, medidos a partir do canto superior esquerdo.
            Vector2 ponto = cena.name switch
            {
                "CenaInicial" => new Vector2(1244f, 524f),
                "SalaBIA" => new Vector2(889f, 362f),
                "SalaConsulta" => new Vector2(437f, 398f),
                "AcervoGeral" => new Vector2(264f, 427f),
                "Banheiro" => new Vector2(1293f, 334f),
                _ => Vector2.zero
            };
            salaMapeada = ponto != Vector2.zero;
            if (!salaMapeada) return;

            Vector2 ancora = new Vector2(ponto.x / planta.width, 1f - ponto.y / planta.height);
            float meiaLargura = MeiaLarguraMarcador / planta.width;
            marcador.anchorMin = ancora - new Vector2(meiaLargura, AlturaAbaixoDoPonto / planta.height);
            marcador.anchorMax = ancora + new Vector2(meiaLargura, AlturaAcimaDoPonto / planta.height);
        }

        private void DefinirAberto(bool aberto)
        {
            Aberto = aberto;
            canvas.enabled = aberto;
        }

        private void ConstruirInterface(Texture2D texturaMarcador)
        {
            GameObject camada = new GameObject("CanvasMapa", typeof(Canvas));
            camada.transform.SetParent(transform, false);
            canvas = camada.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 31500; // Acima do objetivo, abaixo do fade de transição.

            GameObject fundo = new GameObject("FundoMapa", typeof(Image));
            fundo.transform.SetParent(camada.transform, false);
            Image imagemFundo = fundo.GetComponent<Image>();
            imagemFundo.color = new Color32(7, 12, 25, 255);
            imagemFundo.raycastTarget = false;
            imagemFundo.rectTransform.anchorMin = Vector2.zero;
            imagemFundo.rectTransform.anchorMax = Vector2.one;
            imagemFundo.rectTransform.sizeDelta = Vector2.zero;

            GameObject desenho = new GameObject("PlantaTerreo", typeof(RawImage), typeof(AspectRatioFitter));
            desenho.transform.SetParent(fundo.transform, false);
            RawImage imagemPlanta = desenho.GetComponent<RawImage>();
            imagemPlanta.texture = planta;
            imagemPlanta.raycastTarget = false;
            AspectRatioFitter proporcao = desenho.GetComponent<AspectRatioFitter>();
            proporcao.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
            proporcao.aspectRatio = (float)planta.width / planta.height;

            GameObject indicador = new GameObject("MarcadorPaulo", typeof(RawImage));
            indicador.transform.SetParent(desenho.transform, false);
            RawImage imagemMarcador = indicador.GetComponent<RawImage>();
            imagemMarcador.texture = texturaMarcador;
            imagemMarcador.raycastTarget = false;
            marcador = imagemMarcador.rectTransform;
            marcador.sizeDelta = Vector2.zero;
        }

        private static bool ApertouM()
        {
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
            return Keyboard.current != null && Keyboard.current.mKey.wasPressedThisFrame;
#else
            return Input.GetKeyDown(KeyCode.M);
#endif
        }
    }
}
