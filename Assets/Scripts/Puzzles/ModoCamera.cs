using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using ProtocoloBiblioteca.Dialogos;
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
using UnityEngine.InputSystem;
#endif

namespace ProtocoloBiblioteca.Puzzles
{
    /// <summary>
    /// Overlay de câmera de segurança, reutilizável em todas as salas. Não cria cena nem ângulo novo:
    /// cobre a visão normal com tom de cor, linhas de varredura, chiado, REC, horário e "CAM 0N".
    /// Objetos com ObjetoDeCamera aparecem ou somem enquanto o modo câmera estiver ativo.
    /// Prefab em Assets/Resources/Puzzles/OverlayCamera. Uso: ModoCamera.Abrir(2, chiado: 0.8f).
    /// </summary>
    public class ModoCamera : MonoBehaviour
    {
        private const string CaminhoPrefab = "Puzzles/OverlayCamera";

        [Header("Câmeras (posição na lista = número da câmera: 1ª = CAM 01)")]
        public string[] nomesDasCameras = { "SALÃO PRINCIPAL", "BANHEIRO", "SALA DE CONSULTA", "ACERVO", "SALA DA BIA" };

        [Header("Referências (preenchidas pelo MontarPuzzles)")]
        public Image tom;
        public RawImage chiado;
        public RawImage linhas;
        public Image pontoRec;
        public TMP_Text textoRec;
        public TMP_Text textoCamera;
        public TMP_Text textoHorario;
        public TMP_Text textoLegenda;
        public TMP_Text textoRodape;

        [Header("Aparência")]
        public Color corTom = new Color(0.12f, 0.38f, 0.28f, 0.16f);
        [Tooltip("Chiado que sempre aparece, mesmo com a imagem limpa.")]
        [Range(0f, 1f)] public float chiadoMinimo = 0.06f;
        [Tooltip("Opacidade do chiado quando ele está no máximo (1).")]
        [Range(0f, 1f)] public float chiadoMaximo = 0.6f;
        [Tooltip("Velocidade com que o chiado sobe ou desce até o novo valor.")]
        [Min(0.1f)] public float velocidadeChiado = 1.5f;
        public Vector2Int resolucaoChiado = new Vector2Int(160, 90);
        [Min(0.01f)] public float intervaloChiado = 0.05f;
        [Tooltip("Pixels de tela por linha de varredura.")]
        [Min(1f)] public float alturaLinha = 3f;
        public string data = "11/11/2026";
        public string textoSair = "[E] ou [Esc] sair da câmera";

        public static bool Ativo { get; private set; }
        public static int CameraAtual { get; private set; }
        public static ModoCamera Atual { get; private set; }
        /// <summary>true ao entrar no modo câmera, false ao sair.</summary>
        public static event Action<bool> Mudou;

        private Texture2D texturaChiado;
        private Texture2D texturaLinhas;
        private Color32[] pixels;
        private Action aoFechar;
        private bool aberto;
        private bool podeSair = true;
        private int frameAbertura;
        private float chiadoAtual;
        private float chiadoAlvo;
        private float proximoChiado;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reiniciar() { Ativo = false; CameraAtual = 0; Atual = null; Mudou = null; }

        // ---------------------------------------------------------------- API

        /// <summary>Liga o modo câmera. chiado: 0 = imagem limpa, 1 = quase só estática.</summary>
        public static ModoCamera Abrir(int numero, float chiado = 0f, Action aoFechar = null, bool podeSair = true)
        {
            if (Atual == null)
            {
                ModoCamera prefab = Resources.Load<ModoCamera>(CaminhoPrefab);
                if (prefab == null)
                {
                    Debug.LogError("[Câmera] Prefab não encontrado em Resources/" + CaminhoPrefab +
                                   ". Rode Tools > Protocolo Biblioteca > Puzzles > 1. Montar base.");
                    return null;
                }
                Atual = Instantiate(prefab);
                Atual.name = "OverlayCamera";
            }
            Atual.Iniciar(numero, chiado, aoFechar, podeSair);
            return Atual;
        }

        public static void Fechar() { if (Atual != null) Atual.FecharInterno(); }

        public static void DefinirChiado(float valor, bool imediato = false)
        {
            if (Atual == null) return;
            Atual.chiadoAlvo = Mathf.Clamp01(valor);
            if (imediato) Atual.chiadoAtual = Atual.chiadoAlvo;
        }

        /// <summary>Texto no centro de baixo (ex.: "Calibração 2/3"). Vazio esconde.</summary>
        public static void DefinirLegenda(string texto)
        {
            if (Atual != null && Atual.textoLegenda != null) Atual.textoLegenda.text = texto ?? "";
        }

        public static void DefinirPodeSair(bool valor)
        {
            if (Atual == null) return;
            Atual.podeSair = valor;
            if (Atual.textoRodape != null) Atual.textoRodape.text = valor ? Atual.textoSair : "";
        }

        public string NomeDaCamera(int numero) =>
            numero >= 1 && numero <= nomesDasCameras.Length ? nomesDasCameras[numero - 1] : "";

        // ---------------------------------------------------------------- ciclo de vida

        private void Awake()
        {
            if (Atual == null) Atual = this;
            CriarTexturas();
            if (!aberto) gameObject.SetActive(false);
        }

        private void Iniciar(int numero, float valorChiado, Action fechou, bool sair)
        {
            gameObject.SetActive(true);
            aoFechar = fechou;
            CameraAtual = numero;
            chiadoAlvo = chiadoAtual = Mathf.Clamp01(valorChiado);
            frameAbertura = Time.frameCount;
            if (tom != null) tom.color = corTom;
            if (textoCamera != null)
            {
                string nome = NomeDaCamera(numero);
                textoCamera.text = "CAM " + numero.ToString("00") + (nome.Length > 0 ? "   " + nome : "");
            }
            if (textoLegenda != null) textoLegenda.text = "";
            DefinirPodeSair(sair);
            AtualizarChiado(true);
            AtualizarHorario();

            if (!aberto) { aberto = true; EstadoPuzzles.Travar(); }
            Ativo = true;
            Mudou?.Invoke(true);
        }

        private void FecharInterno()
        {
            if (!aberto) return;
            aberto = false;
            Ativo = false;
            CameraAtual = 0;
            gameObject.SetActive(false);
            EstadoPuzzles.Soltar();
            Mudou?.Invoke(false);
            Action callback = aoFechar;
            aoFechar = null;
            callback?.Invoke();
        }

        private void OnDestroy()
        {
            if (aberto)
            {
                aberto = false;
                Ativo = false;
                CameraAtual = 0;
                EstadoPuzzles.Soltar();
            }
            if (texturaChiado != null) Destroy(texturaChiado);
            if (texturaLinhas != null) Destroy(texturaLinhas);
            if (Atual == this) Atual = null;
        }

        private void Update()
        {
            if (!aberto) return;
            chiadoAtual = Mathf.MoveTowards(chiadoAtual, chiadoAlvo, Time.unscaledDeltaTime * velocidadeChiado);
            AtualizarChiado(false);
            AtualizarHorario();
            if (pontoRec != null) pontoRec.enabled = Mathf.Repeat(Time.unscaledTime, 1.2f) < 0.7f;

            // Com o terminal aberto por cima, o teclado é dele.
            if (!podeSair || TerminalBIA.Aberto || Time.frameCount <= frameAbertura ||
                Time.frameCount <= TerminalBIA.UltimoFrameFechado) return;
            if (EscApertado() || EntradaDialogo.ConsumirE()) FecharInterno();
        }

        // ---------------------------------------------------------------- visual

        private void CriarTexturas()
        {
            int w = Mathf.Max(8, resolucaoChiado.x), h = Mathf.Max(8, resolucaoChiado.y);
            texturaChiado = new Texture2D(w, h, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Repeat };
            pixels = new Color32[w * h];
            if (chiado != null) chiado.texture = texturaChiado;

            texturaLinhas = new Texture2D(1, 4, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Repeat };
            texturaLinhas.SetPixels32(new[]
            {
                new Color32(0, 0, 0, 110), new Color32(0, 0, 0, 0), new Color32(0, 0, 0, 0), new Color32(0, 0, 0, 30)
            });
            texturaLinhas.Apply();
            if (linhas != null) linhas.texture = texturaLinhas;
        }

        private void AtualizarChiado(bool forcar)
        {
            if (chiado == null || texturaChiado == null) return;
            chiado.color = new Color(1f, 1f, 1f, Mathf.Lerp(chiadoMinimo, chiadoMaximo, chiadoAtual));
            if (linhas != null) linhas.uvRect = new Rect(0f, Time.unscaledTime * 0.05f, 1f, Screen.height / (alturaLinha * 4f));
            if (!forcar && Time.unscaledTime < proximoChiado) return;
            proximoChiado = Time.unscaledTime + intervaloChiado;

            int w = texturaChiado.width, h = texturaChiado.height;
            // Faixa de interferência horizontal, mais forte quanto maior o chiado.
            int faixa = UnityEngine.Random.Range(0, h);
            int alturaFaixa = Mathf.RoundToInt(chiadoAtual * h * 0.15f);
            for (int y = 0; y < h; y++)
            {
                bool naFaixa = y >= faixa && y < faixa + alturaFaixa;
                for (int x = 0; x < w; x++)
                {
                    byte g = (byte)UnityEngine.Random.Range(0, 256);
                    if (naFaixa) g = (byte)Mathf.Min(255, g + 90);
                    // Pixels escuros ficam transparentes: a sala continua visível por trás do chiado.
                    pixels[y * w + x] = new Color32(g, g, g, (byte)(g * g / 255 * g / 255));
                }
            }
            texturaChiado.SetPixels32(pixels);
            texturaChiado.Apply(false);

            // Tremida da imagem com chiado alto.
            float tremida = chiadoAtual > 0.45f ? UnityEngine.Random.Range(-0.02f, 0.02f) * chiadoAtual : 0f;
            chiado.uvRect = new Rect(UnityEngine.Random.value, UnityEngine.Random.value + tremida, 1f, 1f);
        }

        private void AtualizarHorario()
        {
            if (textoHorario == null) return;
            string hora = "--:--:--";
            if (TempoDoJogo.Instancia != null)
            {
                float minutos = TempoDoJogo.HorarioExato;
                int h = Mathf.FloorToInt(minutos / 60f) % 24;
                int m = Mathf.FloorToInt(minutos) % 60;
                int s = Mathf.FloorToInt((minutos - Mathf.Floor(minutos)) * 60f);
                hora = h.ToString("00") + ":" + m.ToString("00") + ":" + s.ToString("00");
            }
            textoHorario.text = data + "   " + hora;
        }

        private static bool EscApertado()
        {
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
            return Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
#else
            return Input.GetKeyDown(KeyCode.Escape);
#endif
        }
    }
}
