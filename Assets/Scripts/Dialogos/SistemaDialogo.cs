using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using ProtocoloBiblioteca.Transicao;
using ProtocoloBiblioteca.Efeitos;

namespace ProtocoloBiblioteca.Dialogos
{
    [DefaultExecutionOrder(-100)]
    public class SistemaDialogo : MonoBehaviour
    {
        [SerializeField] private TextAsset roteiroArquivo;
        [SerializeField, Min(0f)] private float caracteresPorSegundo = 35f;
        private static SistemaDialogo instancia;
        public static bool Ocupado => instancia != null && (instancia.conversa != null || instancia.escolhas != null || instancia.Sequencia);
        public bool Sequencia { get; set; }
        public string ConversaAtual => conversa != null ? conversa.id : null;

        private Roteiro roteiro;
        private Conversa conversa;
        private int indice, caracteres, selecao, frameInicio;
        private float revelados, animacao, tempoCompleta;
        // Tempo que a fala completa fica na tela antes de liberar o avanço.
        private const float EsperaAposFala = 1f;
        private bool PodeAvancar => tempoCompleta >= EsperaAposFala;
        private Action aoTerminar;
        private Action<int> aoEscolher;
        private string[] escolhas;
        private Transform interlocutor, jogador;
        private RectTransform raiz, balao;
        private CanvasGroup grupo;
        private Image fundo;
        private RectTransform pensamentoMaior, pensamentoMenor;
        private Sprite spriteFundo;
        private Texture2D texturaFundo;
        private Material materialObjetivo;
        private TextMeshProUGUI nome, corpo, rodape, objetivo;
        private InteracaoNarrativa[] interacoes;
        private PortaTransicao[] portas;
        private InteracaoNarrativa proxima;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reiniciar() { instancia = null; }

        private void Awake()
        {
            instancia = this;
            if (roteiroArquivo == null) roteiroArquivo = Resources.Load<TextAsset>("Dialogos/roteiro");
            if (roteiroArquivo == null) { Debug.LogError("[Diálogos] Roteiro não encontrado."); enabled = false; return; }
            roteiro = JsonUtility.FromJson<Roteiro>(roteiroArquivo.text);
            ConstruirInterface();
        }

        private void Start()
        {
            Movimento movimento = FindFirstObjectByType<Movimento>();
            jogador = movimento != null ? movimento.transform : null;
            interacoes = FindObjectsByType<InteracaoNarrativa>(FindObjectsSortMode.None);
            portas = FindObjectsByType<PortaTransicao>(FindObjectsSortMode.None);
        }

        public void DefinirVelocidade(float valor) { caracteresPorSegundo = Mathf.Max(0f, valor); }

        public bool Iniciar(string id, Transform alvo = null, Action terminou = null)
        {
            if (conversa != null || escolhas != null || GerenciadorDeTransicao.Ocupado || roteiro == null) return false;
            Conversa encontrada = roteiro.Encontrar(id);
            if (encontrada == null || encontrada.falas == null || encontrada.falas.Length == 0)
            { Debug.LogWarning("[Diálogos] Conversa vazia ou inexistente: " + id); return false; }
            LimparPrompt();
            conversa = encontrada;
            aoTerminar = terminou;
            interlocutor = alvo;
            indice = 0;
            MostrarFala();
            return true;
        }

        public void Avancar()
        {
            if (conversa == null || !PodeAvancar) return;
            Sons.Tocar(Som.DialogoAvancar);
            indice++;
            if (indice < conversa.falas.Length) { MostrarFala(); return; }
            conversa = null;
            balao.gameObject.SetActive(false);
            Action callback = aoTerminar;
            aoTerminar = null;
            callback?.Invoke();
        }

        private void MostrarFala()
        {
            balao.gameObject.SetActive(true);
            Fala fala = conversa.falas[indice];
            bool bia = fala.personagem == "BIA";
            nome.text = fala.personagem + (fala.pensamento ? " · pensamento" : "");
            nome.color = bia ? new Color32(125, 218, 255, 255) : new Color32(250, 224, 172, 255);
            fundo.color = bia ? new Color32(10, 28, 47, 248) : new Color32(26, 29, 39, 248);
            corpo.text = fala.texto;
            // O TMP pode montar a primeira malha só no próximo frame do Canvas.
            // O roteiro usa texto simples, portanto não depende dessa malha para revelar a fala.
            caracteres = fala.texto.Length;
            revelados = caracteresPorSegundo <= 0f ? caracteres : 0f;
            corpo.maxVisibleCharacters = (int)revelados;
            rodape.text = "";
            tempoCompleta = 0f;
            frameInicio = Time.frameCount;
            animacao = 0f;
            balao.sizeDelta = new Vector2(490f, 184f);
        }

        private void Update()
        {
            if (objetivo != null) objetivo.text = "OBJETIVO  " + EstadoNarrativo.Objetivo;
            if (escolhas != null)
            {
                int direcao = EntradaDialogo.DirecaoEscolha();
                if (direcao != 0) { selecao = (selecao + direcao + escolhas.Length) % escolhas.Length; AtualizarEscolhas(); }
                if (Time.frameCount > frameInicio && EntradaDialogo.ConsumirE())
                {
                    int escolhida = selecao;
                    Action<int> callback = aoEscolher;
                    escolhas = null;
                    aoEscolher = null;
                    balao.gameObject.SetActive(false);
                    callback?.Invoke(escolhida);
                }
                return;
            }
            if (conversa != null)
            {
                if (corpo.maxVisibleCharacters < caracteres)
                {
                    int antes = corpo.maxVisibleCharacters;
                    revelados += Time.unscaledDeltaTime * caracteresPorSegundo;
                    corpo.maxVisibleCharacters = caracteresPorSegundo <= 0f ? caracteres : Mathf.Min(caracteres, (int)revelados);
                    if (caracteresPorSegundo > 0f && corpo.maxVisibleCharacters != antes && corpo.maxVisibleCharacters % 3 == 0)
                    Sons.Tocar(Som.DialogoBlip);
                }
                else if (!PodeAvancar)
                {
                    tempoCompleta += Time.unscaledDeltaTime;
                    if (PodeAvancar) rodape.text = "[E] Continuar";
                }
                // O E é consumido mesmo antes da hora, para não disparar outra ação durante a fala.
                if (Time.frameCount > frameInicio && EntradaDialogo.ConsumirE()) Avancar();
                return;
            }
            if (Sequencia || GerenciadorDeTransicao.Ocupado || jogador == null) { LimparPrompt(); return; }
            // Dentro de uma porta, a indicação e o E pertencem à transição.
            if (portas != null) foreach (PortaTransicao porta in portas)
                if (porta != null && porta.isActiveAndEnabled && porta.JogadorNaArea) { LimparPrompt(); return; }
            InteracaoNarrativa candidata = null;
            float menor = float.MaxValue;
            if (interacoes != null) foreach (InteracaoNarrativa interacao in interacoes)
            {
                if (interacao == null || !interacao.isActiveAndEnabled) continue;
                float distancia = Vector2.Distance(jogador.position, interacao.transform.position);
                if (distancia <= interacao.alcance && distancia < menor) { menor = distancia; candidata = interacao; }
            }
            if (candidata != proxima) { LimparPrompt(); proxima = candidata; }
            if (proxima == null) return;
            GerenciadorDeTransicao.MostrarPrompt(proxima, "[E] " + proxima.rotulo, jogador);
            if (EntradaDialogo.ConsumirE()) proxima.Interagir(this);
        }

        private void LateUpdate()
        {
            if (balao == null || !balao.gameObject.activeSelf) return;
            animacao = Mathf.Min(1f, animacao + Time.unscaledDeltaTime / 0.16f);
            grupo.alpha = animacao;
            balao.localScale = Vector3.one * Mathf.Lerp(0.97f, 1f, Mathf.SmoothStep(0f, 1f, animacao));
            bool bia = escolhas != null || (conversa != null && conversa.falas[indice].personagem == "BIA");
            Transform alvo = bia ? interlocutor : jogador;
            Vector2 ponto = new Vector2(0f, -raiz.rect.height * 0.15f);
            if (alvo != null && Camera.main != null)
                RectTransformUtility.ScreenPointToLocalPointInRectangle(raiz, Camera.main.WorldToScreenPoint(alvo.position + Vector3.up * 1.15f), null, out ponto);
            float ancoraOriginal = ponto.x;
            float meiaLargura = balao.sizeDelta.x / 2f;
            ponto.x = Mathf.Clamp(ponto.x, -raiz.rect.width / 2f + meiaLargura + 16f, raiz.rect.width / 2f - meiaLargura - 16f);
            ponto.y = Mathf.Clamp(ponto.y, -raiz.rect.height / 2f + 30f, raiz.rect.height / 2f - balao.sizeDelta.y - 65f);
            balao.anchoredPosition = ponto;
            bool pensando = conversa != null && conversa.falas[indice].pensamento;
            pensamentoMaior.gameObject.SetActive(pensando);
            pensamentoMenor.gameObject.SetActive(pensando);
            float caudaX = Mathf.Clamp(ancoraOriginal - ponto.x, -meiaLargura + 24f, meiaLargura - 24f);
            pensamentoMaior.anchoredPosition = new Vector2(caudaX, -9f);
            pensamentoMenor.anchoredPosition = new Vector2(caudaX + 5f, -23f);
        }

        private void LimparPrompt()
        {
            if (proxima != null) GerenciadorDeTransicao.EsconderPrompt(proxima);
            proxima = null;
        }

        public void ConversarComBia(Transform terminal)
        {
            if (!EstadoNarrativo.ConheceuBia)
            {
                Iniciar("bia_primeiro_contato", terminal, () =>
                {
                    EstadoNarrativo.ConheceuBia = true;
                    EstadoNarrativo.Objetivo = "Examinar pistas e conferir as orientações da BIA.";
                    AbrirEscolhasBia(terminal);
                });
            }
            else AbrirEscolhasBia(terminal);
        }

        private void AbrirEscolhasBia(Transform terminal)
        {
            interlocutor = terminal;
            escolhas = new[] { "Como eu saio daqui?", "O que aconteceu com sua memória?", EstadoNarrativo.LeuAviso ? "Encontrei um aviso sobre você." : "Por onde eu começo?", "Vou explorar a biblioteca." };
            selecao = 0;
            aoEscolher = opcao =>
            {
                if (opcao == 3) { Iniciar("bia_despedida", terminal); return; }
                string id = opcao == 0 ? "bia_saida" : opcao == 1 ? "bia_memoria" : EstadoNarrativo.LeuAviso ? "bia_aviso" : EstadoNarrativo.Fragmentos > 0 ? "bia_progresso" : "bia_dica";
                Iniciar(id, terminal, () => AbrirEscolhasBia(terminal));
            };
            nome.text = "BIA · comunicação";
            nome.color = new Color32(125, 218, 255, 255);
            fundo.color = new Color32(10, 28, 47, 248);
            rodape.text = "[↑ / ↓] Selecionar     [E] Confirmar";
            balao.sizeDelta = new Vector2(560f, 244f);
            frameInicio = Time.frameCount;
            animacao = 0f;
            balao.gameObject.SetActive(true);
            AtualizarEscolhas();
        }

        private void AtualizarEscolhas()
        {
            string texto = "";
            for (int i = 0; i < escolhas.Length; i++) texto += (i == selecao ? "> " : "   ") + escolhas[i] + (i < escolhas.Length - 1 ? "\n" : "");
            corpo.text = texto;
            corpo.maxVisibleCharacters = int.MaxValue;
        }

        private void ConstruirInterface()
        {
            GameObject canvasGo = new GameObject("CanvasDialogos", typeof(Canvas), typeof(CanvasScaler));
            canvasGo.transform.SetParent(transform, false);
            Canvas canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 31000;
            CanvasScaler escala = canvasGo.GetComponent<CanvasScaler>();
            escala.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            escala.referenceResolution = new Vector2(1280f, 720f);
            escala.matchWidthOrHeight = 0.5f;
            raiz = canvasGo.GetComponent<RectTransform>();

            GameObject painel = new GameObject("Balao", typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
            painel.transform.SetParent(raiz, false);
            balao = painel.GetComponent<RectTransform>();
            balao.pivot = new Vector2(0.5f, 0f);
            fundo = painel.GetComponent<Image>();
            spriteFundo = CriarFundoArredondado();
            fundo.sprite = spriteFundo;
            fundo.type = Image.Type.Sliced;
            fundo.raycastTarget = false;
            grupo = painel.GetComponent<CanvasGroup>();
            grupo.blocksRaycasts = false;
            pensamentoMaior = PontoPensamento("Pensamento maior", 14f);
            pensamentoMenor = PontoPensamento("Pensamento menor", 8f);
            nome = Texto("Personagem", balao, 19f, FontStyles.Bold);
            Encaixar(nome.rectTransform, new Vector2(20f, -38f), new Vector2(-20f, -12f), true);
            corpo = Texto("Fala", balao, 25f, FontStyles.Normal);
            corpo.alignment = TextAlignmentOptions.TopLeft;
            corpo.textWrappingMode = TextWrappingModes.Normal;
            corpo.overflowMode = TextOverflowModes.Overflow;
            corpo.rectTransform.anchorMin = Vector2.zero;
            corpo.rectTransform.anchorMax = Vector2.one;
            corpo.rectTransform.offsetMin = new Vector2(20f, 43f);
            corpo.rectTransform.offsetMax = new Vector2(-20f, -45f);
            rodape = Texto("Controles", balao, 17f, FontStyles.Normal);
            rodape.color = new Color32(190, 201, 213, 255);
            Encaixar(rodape.rectTransform, new Vector2(20f, 10f), new Vector2(-20f, 35f), false);
            painel.SetActive(false);

            objetivo = Texto("Objetivo", raiz, 20f, FontStyles.Normal);
            objetivo.rectTransform.anchorMin = new Vector2(0f, 1f);
            objetivo.rectTransform.anchorMax = Vector2.one;
            objetivo.rectTransform.offsetMin = new Vector2(22f, -43f);
            objetivo.rectTransform.offsetMax = new Vector2(-22f, -10f);
            objetivo.alignment = TextAlignmentOptions.TopLeft;
            materialObjetivo = new Material(objetivo.fontSharedMaterial);
            objetivo.fontSharedMaterial = materialObjetivo;
            objetivo.outlineWidth = 0.25f;
            objetivo.outlineColor = Color.black;
        }

        private Sprite CriarFundoArredondado()
        {
            const int tamanho = 32;
            const float raio = 10f;
            texturaFundo = new Texture2D(tamanho, tamanho, TextureFormat.RGBA32, false);
            texturaFundo.filterMode = FilterMode.Bilinear;
            Color[] pixels = new Color[tamanho * tamanho];
            for (int y = 0; y < tamanho; y++) for (int x = 0; x < tamanho; x++)
            {
                float dx = Mathf.Max(raio - x - 0.5f, x + 0.5f - (tamanho - raio), 0f);
                float dy = Mathf.Max(raio - y - 0.5f, y + 0.5f - (tamanho - raio), 0f);
                pixels[y * tamanho + x] = new Color(1f, 1f, 1f, Mathf.Clamp01(raio - Mathf.Sqrt(dx * dx + dy * dy)));
            }
            texturaFundo.SetPixels(pixels);
            texturaFundo.Apply();
            return Sprite.Create(texturaFundo, new Rect(0f, 0f, tamanho, tamanho), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(10f, 10f, 10f, 10f));
        }

        private RectTransform PontoPensamento(string id, float tamanho)
        {
            GameObject go = new GameObject(id, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(balao, false);
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0f);
            rect.sizeDelta = Vector2.one * tamanho;
            Image imagem = go.GetComponent<Image>();
            imagem.sprite = spriteFundo;
            imagem.type = Image.Type.Sliced;
            imagem.color = new Color32(26, 29, 39, 248);
            imagem.raycastTarget = false;
            return rect;
        }

        private static TextMeshProUGUI Texto(string id, Transform pai, float tamanho, FontStyles estilo)
        {
            GameObject go = new GameObject(id, typeof(RectTransform));
            go.transform.SetParent(pai, false);
            TextMeshProUGUI texto = go.AddComponent<TextMeshProUGUI>();
            texto.fontSize = tamanho;
            texto.fontStyle = estilo;
            texto.color = new Color32(243, 245, 249, 255);
            texto.richText = false;
            texto.raycastTarget = false;
            return texto;
        }

        private static void Encaixar(RectTransform rect, Vector2 minimo, Vector2 maximo, bool topo)
        {
            rect.anchorMin = new Vector2(0f, topo ? 1f : 0f);
            rect.anchorMax = new Vector2(1f, topo ? 1f : 0f);
            rect.offsetMin = minimo;
            rect.offsetMax = maximo;
        }

        private void OnDestroy()
        {
            LimparPrompt();
            if (instancia == this) instancia = null;
            if (materialObjetivo != null) Destroy(materialObjetivo);
            if (spriteFundo != null) Destroy(spriteFundo);
            if (texturaFundo != null) Destroy(texturaFundo);
        }
    }
}
