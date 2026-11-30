using System;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using ProtocoloBiblioteca.Dialogos;
using ProtocoloBiblioteca.Transicao;
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
using UnityEngine.InputSystem;
#endif

namespace ProtocoloBiblioteca.Puzzles
{
    public enum CampoCorrompido { Estante, Prateleira }

    [Serializable]
    public class RegistroCatalogo
    {
        public string titulo = "Livro";
        public string codigo = "000.0 XXX";
        [Tooltip("Localização CERTA (a que aparece na anotação da câmera).")]
        [Min(1)] public int estante = 1;
        [Min(1)] public int prateleira = 1;
        [Tooltip("Qual campo aparece corrompido no catálogo.")]
        public CampoCorrompido campoCorrompido = CampoCorrompido.Prateleira;
        [Tooltip("Parte da chave revelada quando o registro é corrigido.")]
        public string parteDaChave = "XX";
    }

    /// <summary>
    /// PUZZLE 2 – CATÁLOGO (SalaConsulta). O computador mostra registros de livros com um campo
    /// corrompido cada. A localização certa só aparece na câmera da sala (CAM 03), como anotação
    /// em tinta invisível. Cada registro corrigido revela uma parte da chave, na ordem do catálogo.
    /// Com tudo corrigido, T abre o terminal da BIA.
    /// </summary>
    public class PuzzleCatalogo : MonoBehaviour
    {
        [Header("Fragmento")]
        public FragmentoBIA fragmento;

        [Header("Interação")]
        public Transform computador;
        [Min(0.1f)] public float alcance = 1.0f;
        public string rotulo = "Consultar catálogo";

        [Header("Câmera")]
        [Min(1)] public int numeroCamera = 3;
        public string legendaCamera = "Procure o registro da última consulta válida";

        [Header("Registros (na ordem em que aparecem no catálogo)")]
        public RegistroCatalogo[] registros;
        [Min(1)] public int totalEstantes = 2;
        [Min(1)] public int totalPrateleiras = 6;
        [Tooltip("Segundos de \"verificando\" depois de um registro errado, para desestimular o chute.")]
        [Min(0f)] public float esperaAposErro = 2.5f;

        [Header("Anotação em tinta invisível (só na CAM 03)")]
        public TMP_Text anotacao;
        [Tooltip("Monta o texto da anotação a partir dos registros acima (mantém tudo coerente).")]
        public bool gerarAnotacao = true;
        public string cabecalhoAnotacao = "ultima consulta:";

        [Header("Arte da tela")]
        [Tooltip("Moldura de monitor (pixel art). Vazio = janela lisa.")]
        public Sprite molduraMonitor;
        [Tooltip("Onde fica a tela dentro da moldura, em pixels de UI: esquerda, baixo, direita, cima.")]
        public Vector4 margemTela = new Vector4(60f, 92f, 60f, 56f);
        public Vector2 tamanhoMonitor = new Vector2(1120f, 640f);

        [Header("Textos  ({0} = número do registro, {1} = parte da chave)")]
        public string titulo = "CATÁLOGO DA BIBLIOTECA   //   ÍNDICE DO ACERVO";
        [TextArea(2, 4)] public string aviso = "Falha no ÍNDICE: 3 registros com localização corrompida.\nA última consulta válida ficou registrada pela câmera da sala (CAM 03).";
        public string rodape = "Setas: escolher registro e valor     Enter: gravar     C: câmera da sala     Esc: sair";
        public string rodapeCompleto = "T: abrir terminal da BIA     C: câmera da sala     Esc: sair";
        public string msgCorreto = "Registro {0} restaurado. Parte da chave: {1}";
        public string msgErrado = "<color=#FF8A80>Localização recusada para o registro {0}. Confira a gravação.</color>";
        public string msgSemValor = "<color=#FFE07A>Escolha um valor com as setas para os lados antes de gravar.</color>";
        public string msgVerificando = "Verificando registro...";
        public string msgCompleto = "Todos os registros corrigidos. Junte as partes da chave na ordem do catálogo.";
        public string msgRestaurado = "Índice restaurado pela BIA. Estantes do Acervo liberadas.";
        public string marcaRegistro = "catalogo/registro";

        public bool Completo
        {
            get
            {
                if (registros == null) return false;
                for (int i = 0; i < registros.Length; i++) if (!corrigido[i]) return false;
                return true;
            }
        }

        private int[] valores;
        private bool[] corrigido;
        private int selecionado;
        private bool aberto;
        private int frameAbertura;
        private float bloqueadoAte;
        private string mensagem = "";
        private Transform jogador;

        // interface
        private GameObject raiz;
        private TMP_Text textoTitulo, textoAviso, textoMensagem, textoRodape;
        private TMP_Text[] textosRegistros;
        private Image[] destaques;
        private Sprite fundoArredondado;

        private void Start()
        {
            int n = registros != null ? registros.Length : 0;
            valores = new int[n];
            corrigido = new bool[n];
            for (int i = 0; i < n; i++)
            {
                corrigido[i] = EstadoPuzzles.Marcado(marcaRegistro + i);
                if (corrigido[i]) valores[i] = ValorCerto(i);
            }
            if (anotacao != null && gerarAnotacao) anotacao.text = MontarAnotacao();
        }

        private void OnDisable() { GerenciadorDeTransicao.EsconderPrompt(this); }

        private void OnDestroy()
        {
            if (aberto) EstadoPuzzles.Soltar();
        }

        // ---------------------------------------------------------------- interação no mundo

        private void Update()
        {
            if (aberto) { AtualizarAberto(); return; }
            if (ModoCamera.Ativo || TerminalBIA.Aberto) return;

            if (jogador == null)
            {
                Movimento mov = FindAnyObjectByType<Movimento>();
                if (mov == null) return;
                jogador = mov.transform;
            }
            Vector3 ponto = computador != null ? computador.position : transform.position;
            bool perto = Vector2.Distance(jogador.position, ponto) <= alcance;
            if (!perto || SistemaDialogo.Ocupado || GerenciadorDeTransicao.Ocupado || EstadoPuzzles.TelaAberta)
            {
                GerenciadorDeTransicao.EsconderPrompt(this);
                return;
            }
            GerenciadorDeTransicao.MostrarPrompt(this, "[E] " + rotulo, jogador);
            if (EntradaDialogo.ConsumirE()) AbrirCatalogo();
        }

        public void AbrirCatalogo()
        {
            GerenciadorDeTransicao.EsconderPrompt(this);
            if (raiz == null) ConstruirInterface();
            if (!aberto) { aberto = true; EstadoPuzzles.Travar(); }
            raiz.SetActive(true);
            frameAbertura = Time.frameCount;
            if (fragmento != null && EstadoPuzzles.Restaurado(fragmento.nome)) mensagem = msgRestaurado;
            else if (Completo) mensagem = msgCompleto;
            Redesenhar();
        }

        public void FecharCatalogo()
        {
            if (!aberto) return;
            aberto = false;
            if (raiz != null) raiz.SetActive(false);
            EstadoPuzzles.Soltar();
        }

        private void AtualizarAberto()
        {
            if (TerminalBIA.Aberto || Time.frameCount <= frameAbertura || Time.frameCount <= TerminalBIA.UltimoFrameFechado)
                return;

            if (Time.unscaledTime < bloqueadoAte) { Redesenhar(); return; }
            if (bloqueadoAte > 0f) { bloqueadoAte = 0f; Redesenhar(); }

            if (Apertou(Tecla.Sair) || EntradaDialogo.ConsumirE()) { FecharCatalogo(); return; }
            if (Apertou(Tecla.Camera)) { AbrirCamera(); return; }
            if (Apertou(Tecla.Terminal) && Completo) { TerminalBIA.Abrir(fragmento, AoRestaurar, Redesenhar); return; }

            int n = registros.Length;
            if (Apertou(Tecla.Cima)) { selecionado = (selecionado + n - 1) % n; Redesenhar(); }
            if (Apertou(Tecla.Baixo)) { selecionado = (selecionado + 1) % n; Redesenhar(); }
            if (!corrigido[selecionado])
            {
                if (Apertou(Tecla.Esquerda)) MudarValor(-1);
                if (Apertou(Tecla.Direita)) MudarValor(1);
                if (Apertou(Tecla.Enter)) Gravar(selecionado);
            }
        }

        // ---------------------------------------------------------------- lógica

        private int Maximo(int i) => registros[i].campoCorrompido == CampoCorrompido.Estante ? totalEstantes : totalPrateleiras;

        private int ValorCerto(int i) =>
            registros[i].campoCorrompido == CampoCorrompido.Estante ? registros[i].estante : registros[i].prateleira;

        private void MudarValor(int direcao)
        {
            int max = Maximo(selecionado);
            int v = valores[selecionado];
            v = v == 0 ? (direcao > 0 ? 1 : max) : ((v - 1 + direcao + max) % max) + 1;
            valores[selecionado] = v;
            mensagem = "";
            Redesenhar();
        }

        private void Gravar(int i)
        {
            if (valores[i] == 0) { mensagem = msgSemValor; Redesenhar(); return; }
            if (valores[i] == ValorCerto(i))
            {
                corrigido[i] = true;
                EstadoPuzzles.Marcar(marcaRegistro + i);
                mensagem = Completo ? msgCompleto : string.Format(msgCorreto, i + 1, registros[i].parteDaChave);
            }
            else
            {
                mensagem = string.Format(msgErrado, i + 1);
                bloqueadoAte = Time.unscaledTime + esperaAposErro;
            }
            Redesenhar();
        }

        private void AbrirCamera()
        {
            // Liga a câmera antes de esconder o catálogo, para o jogador não ficar solto nem por um frame.
            ModoCamera.Abrir(numeroCamera, 0f, AoFecharCamera);
            ModoCamera.DefinirLegenda(legendaCamera);
            FecharCatalogo();
        }

        private void AoFecharCamera() { AbrirCatalogo(); }

        private void AoRestaurar()
        {
            mensagem = msgRestaurado;
            Redesenhar();
        }

        /// <summary>Texto da anotação montado a partir dos registros (também usado pelo gerador da arte).</summary>
        public string MontarAnotacao()
        {
            StringBuilder sb = new StringBuilder(cabecalhoAnotacao);
            foreach (RegistroCatalogo r in registros)
                sb.Append('\n').Append(r.codigo).Append("  ->  E").Append(r.estante.ToString("00")).Append(" / P").Append(r.prateleira);
            return sb.ToString();
        }

        // ---------------------------------------------------------------- interface

        private void Redesenhar()
        {
            if (raiz == null) return;
            bool restaurado = fragmento != null && EstadoPuzzles.Restaurado(fragmento.nome);
            textoTitulo.text = titulo;
            textoAviso.text = aviso;
            textoRodape.text = Completo && !restaurado ? rodapeCompleto : rodape;
            string msg = Time.unscaledTime < bloqueadoAte ? msgVerificando + "   " + mensagem : mensagem;
            textoMensagem.text = msg;

            for (int i = 0; i < textosRegistros.Length; i++)
            {
                RegistroCatalogo r = registros[i];
                bool sel = i == selecionado;
                destaques[i].color = sel ? new Color(0.22f, 0.4f, 0.7f, 0.55f) : new Color(0.1f, 0.13f, 0.2f, 0.9f);
                string est = Campo(i, CampoCorrompido.Estante, r.estante.ToString("00"), sel);
                string pra = Campo(i, CampoCorrompido.Prateleira, r.prateleira.ToString(), sel);
                string estado = corrigido[i]
                    ? "<color=#7FFFA0>[OK]   parte da chave: <b>" + r.parteDaChave + "</b></color>"
                    : "<color=#FF8A80>[CORROMPIDO]</color>";
                textosRegistros[i].text = (sel ? "<color=#FFE07A>></color> " : "   ") + "<b>" + (i + 1) + ". " + r.titulo + "</b>" +
                                          "   <color=#8FA3B8>" + r.codigo + "</color>\n" +
                                          "     Estante: " + est + "      Prateleira: " + pra + "      " + estado;
            }
        }

        private string Campo(int i, CampoCorrompido campo, string valorCerto, bool selecionadoAgora)
        {
            if (registros[i].campoCorrompido != campo || corrigido[i]) return valorCerto;
            string v = valores[i] == 0 ? "??" : (campo == CampoCorrompido.Estante ? valores[i].ToString("00") : valores[i].ToString());
            return selecionadoAgora ? "<color=#FFE07A>« " + v + " »</color>" : "<color=#FFE07A>" + v + "</color>";
        }

        private void ConstruirInterface()
        {
            raiz = new GameObject("TelaCatalogo", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
            raiz.transform.SetParent(transform, false);
            Canvas canvas = raiz.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 31300; // abaixo do terminal (31400), acima dos diálogos
            CanvasScaler escala = raiz.GetComponent<CanvasScaler>();
            escala.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            escala.referenceResolution = new Vector2(1280f, 720f);
            escala.matchWidthOrHeight = 0.5f;

            RectTransform escuro = Painel("Escurecer", raiz.transform, new Color(0f, 0f, 0f, 0.75f));
            escuro.anchorMin = Vector2.zero; escuro.anchorMax = Vector2.one; escuro.offsetMin = escuro.offsetMax = Vector2.zero;

            // Monitor em pixel art (ou janela lisa, se não houver arte) e a área de tela dentro dele.
            RectTransform janela = Painel("Monitor", raiz.transform, new Color(0.05f, 0.07f, 0.12f, 0.97f));
            janela.anchorMin = janela.anchorMax = new Vector2(0.5f, 0.5f);
            RectTransform tela;
            if (molduraMonitor != null)
            {
                Image imagem = janela.GetComponent<Image>();
                imagem.sprite = molduraMonitor;
                imagem.color = Color.white;
                janela.sizeDelta = tamanhoMonitor;
                tela = Painel("Tela", janela, Color.clear);
                Encaixar(tela, Vector2.zero, Vector2.one, new Vector2(margemTela.x, margemTela.y), new Vector2(-margemTela.z, -margemTela.w));
            }
            else
            {
                janela.sizeDelta = new Vector2(1060f, 580f);
                Outline borda = janela.gameObject.AddComponent<Outline>();
                borda.effectColor = new Color(0.45f, 0.65f, 1f, 0.5f);
                borda.effectDistance = new Vector2(2f, -2f);
                tela = janela;
            }

            RectTransform barra = Painel("Barra", tela, new Color(0.1f, 0.2f, 0.36f, 0.85f));
            barra.anchorMin = new Vector2(0f, 1f); barra.anchorMax = Vector2.one;
            barra.offsetMin = new Vector2(0f, -44f); barra.offsetMax = Vector2.zero;
            textoTitulo = Texto("Titulo", barra, 20f, FontStyles.Bold, new Color(0.75f, 0.87f, 1f));
            Encaixar(textoTitulo.rectTransform, Vector2.zero, Vector2.one, new Vector2(18f, 0f), new Vector2(-18f, 0f));

            textoAviso = Texto("Aviso", tela, 18f, FontStyles.Normal, new Color(1f, 0.82f, 0.45f));
            Encaixar(textoAviso.rectTransform, new Vector2(0f, 1f), Vector2.one, new Vector2(20f, -106f), new Vector2(-20f, -50f));

            int n = registros.Length;
            textosRegistros = new TMP_Text[n];
            destaques = new Image[n];
            for (int i = 0; i < n; i++)
            {
                // Com mais de 3 registros as faixas ficam mais baixas para caber tudo na tela.
                float passo = n > 3 ? 62f : 88f;
                float topo = -112f - i * passo;
                RectTransform faixa = Painel("Registro" + (i + 1), tela, Color.clear);
                Encaixar(faixa, new Vector2(0f, 1f), Vector2.one, new Vector2(12f, topo - (passo - 8f)), new Vector2(-12f, topo));
                destaques[i] = faixa.GetComponent<Image>();
                textosRegistros[i] = Texto("Texto", faixa, n > 3 ? 18f : 20f, FontStyles.Normal, new Color(0.88f, 0.92f, 0.97f));
                Encaixar(textosRegistros[i].rectTransform, Vector2.zero, Vector2.one, new Vector2(12f, 6f), new Vector2(-12f, -6f));
                textosRegistros[i].alignment = TextAlignmentOptions.Left;
            }

            textoMensagem = Texto("Mensagem", tela, 19f, FontStyles.Bold, new Color(0.7f, 1f, 0.8f));
            Encaixar(textoMensagem.rectTransform, Vector2.zero, new Vector2(1f, 0f), new Vector2(20f, 40f), new Vector2(-20f, 76f));
            textoRodape = Texto("Rodape", tela, 15f, FontStyles.Normal, new Color(0.6f, 0.68f, 0.78f));
            Encaixar(textoRodape.rectTransform, Vector2.zero, new Vector2(1f, 0f), new Vector2(20f, 6f), new Vector2(-20f, 34f));
            raiz.SetActive(false);
        }

        private static RectTransform Painel(string nome, Transform pai, Color cor)
        {
            GameObject go = new GameObject(nome, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(pai, false);
            Image img = go.GetComponent<Image>();
            img.color = cor;
            img.raycastTarget = false;
            return go.GetComponent<RectTransform>();
        }

        private static TMP_Text Texto(string nome, Transform pai, float tamanho, FontStyles estilo, Color cor)
        {
            GameObject go = new GameObject(nome, typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(pai, false);
            TextMeshProUGUI t = go.GetComponent<TextMeshProUGUI>();
            if (TMP_Settings.defaultFontAsset != null) t.font = TMP_Settings.defaultFontAsset;
            t.fontSize = tamanho;
            t.fontStyle = estilo;
            t.color = cor;
            t.richText = true;
            t.raycastTarget = false;
            t.alignment = TextAlignmentOptions.MidlineLeft;
            t.textWrappingMode = TextWrappingModes.Normal;
            return t;
        }

        private static void Encaixar(RectTransform r, Vector2 min, Vector2 max, Vector2 offMin, Vector2 offMax)
        {
            r.anchorMin = min; r.anchorMax = max; r.offsetMin = offMin; r.offsetMax = offMax;
        }

        // ---------------------------------------------------------------- teclas

        private enum Tecla { Cima, Baixo, Esquerda, Direita, Enter, Sair, Camera, Terminal }

        private static bool Apertou(Tecla tecla)
        {
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
            Keyboard k = Keyboard.current;
            if (k == null) return false;
            switch (tecla)
            {
                case Tecla.Cima: return k.upArrowKey.wasPressedThisFrame || k.wKey.wasPressedThisFrame;
                case Tecla.Baixo: return k.downArrowKey.wasPressedThisFrame || k.sKey.wasPressedThisFrame;
                case Tecla.Esquerda: return k.leftArrowKey.wasPressedThisFrame || k.aKey.wasPressedThisFrame;
                case Tecla.Direita: return k.rightArrowKey.wasPressedThisFrame || k.dKey.wasPressedThisFrame;
                case Tecla.Enter: return k.enterKey.wasPressedThisFrame || k.numpadEnterKey.wasPressedThisFrame;
                case Tecla.Sair: return k.escapeKey.wasPressedThisFrame;
                case Tecla.Camera: return k.cKey.wasPressedThisFrame;
                default: return k.tKey.wasPressedThisFrame;
            }
#else
            switch (tecla)
            {
                case Tecla.Cima: return Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W);
                case Tecla.Baixo: return Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S);
                case Tecla.Esquerda: return Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A);
                case Tecla.Direita: return Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D);
                case Tecla.Enter: return Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter);
                case Tecla.Sair: return Input.GetKeyDown(KeyCode.Escape);
                case Tecla.Camera: return Input.GetKeyDown(KeyCode.C);
                default: return Input.GetKeyDown(KeyCode.T);
            }
#endif
        }
    }
}
