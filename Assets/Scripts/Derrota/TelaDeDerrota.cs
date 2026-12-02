using System.Collections;
using System.Collections.Generic;
using ProtocoloBiblioteca.Dialogos;
using ProtocoloBiblioteca.Menu;
using ProtocoloBiblioteca.Puzzles;
using ProtocoloBiblioteca.Transicao;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
using UnityEngine.InputSystem.UI;
#endif

namespace ProtocoloBiblioteca.Derrota
{
    /// <summary>
    /// Tela de derrota (Protocolo: Biblioteca): o tempo acabou, já amanheceu, o alarme disparou,
    /// a polícia chegou e Paulo foi preso. Tem os botões REINICIAR e VOLTAR AO MENU.
    /// Cria a si mesma automaticamente ao rodar o jogo (mesmo padrão do HUDInventario / HUDMapa):
    /// não precisa arrastar nada para nenhuma cena. Ela observa o TempoDoJogo e entra em ação
    /// sozinha quando o tempo esgota, em qualquer sala.
    /// </summary>
    public class TelaDeDerrota : MonoBehaviour
    {
        private const string CenaDoJogo = "CenaInicial";   // mesma cena que o botão JOGAR do menu carrega
        private const string CenaDoMenu = "MainMenu";
        private const string FundoResources = "Derrota/Fundo_Derrota";

        // Paleta do menu (MenuBuilder)
        private static readonly Color Navy = new Color32(8, 16, 32, 235);
        private static readonly Color Blue = new Color32(47, 140, 255, 255);
        private static readonly Color LightBlue = new Color32(191, 224, 255, 255);
        private static readonly Color AlarmeVermelho = new Color32(255, 40, 40, 255);
        private static readonly Color PoliciaVermelha = new Color32(255, 48, 56, 255);
        private static readonly Color PoliciaAzul = new Color32(60, 120, 255, 255);

        private static TelaDeDerrota instancia;

        private bool ativa;
        private bool carregando;
        private float inicio;
        private float inicioPolicia;
        private bool alarmeAtivo;
        private bool policiaAtiva;

        // Interface
        private GameObject raiz;
        private CanvasGroup cortina;
        private CanvasGroup grupoLinha;
        private TextMeshProUGUI textoRelogio;
        private TextMeshProUGUI textoLinha;
        private CanvasGroup caixa;
        private Button botaoReiniciar;
        private Graphic amanhecer;
        private Graphic flashAlarme;
        private Graphic luzVermelha;
        private Graphic luzAzul;
        private readonly List<Object> criados = new List<Object>();

        // Som
        private AudioSource somAlarme;
        private AudioSource somSirene;
        private GameObject eventSystemCriado;

        // ---------------------------------------------------------------- inicialização

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reiniciar() { instancia = null; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Criar()
        {
            if (instancia != null) return;
            GameObject go = new GameObject("TelaDeDerrota");
            DontDestroyOnLoad(go);
            instancia = go.AddComponent<TelaDeDerrota>();
        }

        private void OnDestroy()
        {
            if (instancia == this) instancia = null;
            LimparCriados();
        }

        // ---------------------------------------------------------------- gatilho

        private void Update()
        {
            if (ativa)
            {
                AtualizarEfeitos();
                return;
            }

            TempoDoJogo tempo = TempoDoJogo.Instancia;
            if (tempo == null || !tempo.Esgotado) return;

            // Espera uma troca de sala terminar e fecha terminal/câmera/catálogo abertos.
            if (GerenciadorDeTransicao.Ocupado) return;
            if (EstadoPuzzles.TelaAberta)
            {
                ModoCamera.Fechar();
                TerminalBIA.FecharAtual();
                foreach (PuzzleCatalogo catalogo in FindObjectsByType<PuzzleCatalogo>(FindObjectsSortMode.None))
                    catalogo.FecharCatalogo();
                return;
            }

            Mostrar(tempo);
        }

        // ---------------------------------------------------------------- exibição

        private void Mostrar(TempoDoJogo tempo)
        {
            ativa = true;
            carregando = false;
            alarmeAtivo = false;
            policiaAtiva = false;

            EstadoPuzzles.Travar();   // trava o personagem, como as telas de puzzle fazem
            if (MusicaDeFundo.Instancia != null) MusicaDeFundo.Instancia.Parar(1.2f);

            Construir(string.Format("{0:00}:{1:00}", tempo.HoraAtual, tempo.MinutoAtual));
            inicio = Time.unscaledTime;
            StartCoroutine(Sequencia());
        }

        private IEnumerator Sequencia()
        {
            yield return Esmaecer(cortina, 0f, 1.0f);

            yield return MostrarLinha("Amanheceu.", 1.9f);

            alarmeAtivo = true;
            somAlarme.Play();
            yield return MostrarLinha("O alarme disparou.", 1.9f);

            policiaAtiva = true;
            inicioPolicia = Time.unscaledTime;
            somSirene.Play();
            yield return MostrarLinha("A polícia chegou.", 2.2f);

            // Some o relógio/linhas e abre a caixa com os botões.
            StartCoroutine(Esmaecer(grupoLinha, 0f, 0.5f));
            yield return Esmaecer(textoRelogio.GetComponent<CanvasGroup>(), 0f, 0.5f);

            caixa.gameObject.SetActive(true);
            caixa.alpha = 0f;
            yield return Esmaecer(caixa, 1f, 0.6f);
            caixa.interactable = true;
            caixa.blocksRaycasts = true;

            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(botaoReiniciar.gameObject);
        }

        private IEnumerator MostrarLinha(string texto, float duracao)
        {
            grupoLinha.alpha = 0f;
            textoLinha.text = texto;
            yield return Esmaecer(grupoLinha, 1f, 0.4f);
            yield return new WaitForSecondsRealtime(duracao - 0.4f);
        }

        private static IEnumerator Esmaecer(CanvasGroup grupo, float alvo, float duracao)
        {
            float de = grupo.alpha;
            float t = 0f;
            while (t < duracao)
            {
                t += Time.unscaledDeltaTime;
                grupo.alpha = Mathf.Lerp(de, alvo, Mathf.Clamp01(t / duracao));
                yield return null;
            }
            grupo.alpha = alvo;
        }

        // ---------------------------------------------------------------- efeitos (luzes + sons)

        private void AtualizarEfeitos()
        {
            if (raiz == null) return;
            float t = Time.unscaledTime - inicio;

            // O dia clareando: a luz alaranjada sobe do horizonte aos poucos.
            SetAlfa(amanhecer, Mathf.Clamp01(t / 6f) * 0.55f);

            // Alarme: pisca vermelho pulsando.
            float pulso = alarmeAtivo ? Mathf.Pow(Mathf.Clamp01(Mathf.Sin(t * 8f)), 2f) * 0.20f : 0f;
            SetAlfa(flashAlarme, pulso);

            // Polícia: giroflex vermelho e azul alternando nas laterais; a sirene vai chegando.
            float chegada = policiaAtiva ? Mathf.Clamp01((Time.unscaledTime - inicioPolicia) / 2f) : 0f;
            float s = Mathf.Sin((Time.unscaledTime - inicio) * 7f);
            SetAlfa(luzVermelha, Mathf.Clamp01(s * 3f) * 0.75f * chegada);
            SetAlfa(luzAzul, Mathf.Clamp01(-s * 3f) * 0.75f * chegada);

            if (somSirene != null) somSirene.volume = 0.6f * chegada;
        }

        private static void SetAlfa(Graphic g, float a)
        {
            if (g == null) return;
            Color c = g.color;
            c.a = a;
            g.color = c;
        }

        // ---------------------------------------------------------------- botões

        public void OnRestart()
        {
            if (carregando) return;
            StartCoroutine(IrParaCena(CenaDoJogo));
        }

        public void OnMenu()
        {
            if (carregando) return;
            StartCoroutine(IrParaCena(CenaDoMenu));
        }

        private IEnumerator IrParaCena(string cena)
        {
            if (!Application.CanStreamedLevelBeLoaded(cena))
            {
                Debug.LogError("[Derrota] A cena \"" + cena + "\" não está no Build Settings.");
                yield break;
            }

            carregando = true;
            caixa.interactable = false;
            cortina.blocksRaycasts = true;
            yield return Esmaecer(cortina, 1f, 0.6f);

            // Encerra a partida atual (o próximo "Jogar"/"Reiniciar" começa do zero).
            if (somAlarme != null) somAlarme.Stop();
            if (somSirene != null) somSirene.Stop();
            EstadoNarrativo.NovaPartida();   // zera narrativa e inventário
            EstadoPuzzles.NovaPartida();     // zera fragmentos e marcas dos puzzles
            if (TempoDoJogo.Instancia != null) Destroy(TempoDoJogo.Instancia.gameObject);
            if (MusicaDeFundo.Instancia != null) Destroy(MusicaDeFundo.Instancia.gameObject);
            if (eventSystemCriado != null) Destroy(eventSystemCriado);
            yield return null;   // os Destroy valem no fim do frame

            AsyncOperation op = SceneManager.LoadSceneAsync(cena);
            while (!op.isDone) yield return null;
            yield return null;

            // Já na nova cena: esconde a tela e revela o jogo/menu a partir do preto.
            foreach (Transform filho in raiz.transform)
                if (filho.gameObject != cortina.gameObject) filho.gameObject.SetActive(false);
            if (somAlarme != null) somAlarme.gameObject.SetActive(false);
            yield return Esmaecer(cortina, 0f, 0.6f);

            Esconder();
        }

        private void Esconder()
        {
            if (raiz != null) Destroy(raiz);
            raiz = null;
            LimparCriados();
            ativa = false;
            carregando = false;
        }

        private void LimparCriados()
        {
            foreach (Object o in criados)
                if (o != null) Destroy(o);
            criados.Clear();
        }

        // ---------------------------------------------------------------- construção da interface

        private void Construir(string horario)
        {
            GarantirEventSystem();

            raiz = new GameObject("CanvasDerrota", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            raiz.transform.SetParent(transform, false);
            Canvas canvas = raiz.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 32100;   // acima do HUD, do mapa e do fade de transição (32000)

            CanvasScaler scaler = raiz.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            Transform r = raiz.transform;

            // Fundo: a mesma arte do menu principal (a biblioteca à noite).
            RectTransform fundo = NovaUI("Fundo", r);
            Texture2D arte = Resources.Load<Texture2D>(FundoResources);
            if (arte != null)
            {
                RawImage img = fundo.gameObject.AddComponent<RawImage>();
                img.texture = arte;
                img.raycastTarget = false;
                AspectRatioFitter fit = fundo.gameObject.AddComponent<AspectRatioFitter>();
                fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
                fit.aspectRatio = (float)arte.width / arte.height;
            }
            else
            {
                Esticar(fundo);
                Image img = fundo.gameObject.AddComponent<Image>();
                img.color = new Color32(10, 18, 36, 255);
                img.raycastTarget = false;
            }

            // Escurece (igual ao Overlay do menu) e tinge de amanhecer.
            Image escuro = NovaImagem("Escuro", r, new Color(0f, 0f, 0f, 0.55f));
            Esticar(escuro.rectTransform);

            Texture2D gradVertical = Gradiente(false);
            RawImage amanhecerRaw = NovaRaw("Amanhecer", r, gradVertical, new Color32(255, 150, 70, 0));
            Esticar(amanhecerRaw.rectTransform);
            amanhecer = amanhecerRaw;

            // Luzes da polícia (lados esquerdo/direito) e flash do alarme.
            Texture2D gradHorizontal = Gradiente(true);
            RawImage vermelha = NovaRaw("LuzVermelha", r, gradHorizontal, new Color(PoliciaVermelha.r, PoliciaVermelha.g, PoliciaVermelha.b, 0f));
            AncorarLateral(vermelha.rectTransform, true);
            luzVermelha = vermelha;

            RawImage azul = NovaRaw("LuzAzul", r, gradHorizontal, new Color(PoliciaAzul.r, PoliciaAzul.g, PoliciaAzul.b, 0f));
            azul.uvRect = new Rect(1f, 0f, -1f, 1f);   // espelha o gradiente
            AncorarLateral(azul.rectTransform, false);
            luzAzul = azul;

            flashAlarme = NovaImagem("FlashAlarme", r, new Color(AlarmeVermelho.r, AlarmeVermelho.g, AlarmeVermelho.b, 0f));
            Esticar(flashAlarme.rectTransform);

            // Relógio marcando o fim do prazo + linhas da cena.
            textoRelogio = NovoTexto("Relogio", r, horario, 200, Color.white, TextAlignmentOptions.Center, FontStyles.Bold);
            Colocar(textoRelogio.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 120f), new Vector2(1200f, 240f));
            textoRelogio.gameObject.AddComponent<CanvasGroup>();

            textoLinha = NovoTexto("Linha", r, "", 56, LightBlue, TextAlignmentOptions.Center, FontStyles.Italic);
            Colocar(textoLinha.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -80f), new Vector2(1500f, 100f));
            grupoLinha = textoLinha.gameObject.AddComponent<CanvasGroup>();
            grupoLinha.alpha = 0f;

            // Caixa final (mesmo estilo das caixas de Configurações/Créditos).
            RectTransform caixaRt = NovaCaixa("Caixa", r, new Vector2(1000f, 600f));
            caixa = caixaRt.gameObject.AddComponent<CanvasGroup>();
            caixa.interactable = false;
            caixa.blocksRaycasts = false;

            TextMeshProUGUI titulo = NovoTexto("Titulo", caixaRt, "PAULO FOI PRESO", 76, Color.white, TextAlignmentOptions.Top, FontStyles.Bold);
            Colocar(titulo.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -50f), new Vector2(900f, 110f));

            TextMeshProUGUI msg = NovoTexto("Mensagem", caixaRt,
                "O tempo acabou antes que você encontrasse a saída da biblioteca.",
                38, LightBlue, TextAlignmentOptions.Center);
            Colocar(msg.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 20f), new Vector2(820f, 180f));

            RectTransform rodape = NovaUI("Rodape", caixaRt);
            Colocar(rodape, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 55f), new Vector2(920f, 100f));
            HorizontalLayoutGroup hlg = rodape.gameObject.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = 40;
            hlg.childAlignment = TextAnchor.MiddleCenter;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = true;
            hlg.childForceExpandHeight = true;

            botaoReiniciar = NovoBotao("BtnReiniciar", rodape, "REINICIAR", new Vector2(440f, 100f));
            Button botaoMenu = NovoBotao("BtnMenu", rodape, "VOLTAR AO MENU", new Vector2(440f, 100f));
            botaoReiniciar.onClick.AddListener(OnRestart);
            botaoMenu.onClick.AddListener(OnMenu);
            caixaRt.gameObject.SetActive(false);

            // Cortina preta (começa fechada; abre quando a cena começa).
            Image preto = NovaImagem("Cortina", r, Color.black);
            Esticar(preto.rectTransform);
            cortina = preto.gameObject.AddComponent<CanvasGroup>();
            cortina.alpha = 1f;
            cortina.blocksRaycasts = false;

            // Sons
            somAlarme = NovaFonte("Alarme", CriarClipeAlarme(), 0.5f);
            somSirene = NovaFonte("Sirene", CriarClipeSirene(), 0f);
        }

        private void GarantirEventSystem()
        {
            if (EventSystem.current != null) return;

            eventSystemCriado = new GameObject("EventSystemDerrota", typeof(EventSystem));
            eventSystemCriado.transform.SetParent(transform, false);
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
            InputSystemUIInputModule modulo = eventSystemCriado.AddComponent<InputSystemUIInputModule>();
            modulo.AssignDefaultActions();
#else
            eventSystemCriado.AddComponent<StandaloneInputModule>();
#endif
        }

        // ---------------------------------------------------------------- som (sintetizado, sem arquivos novos)

        private AudioSource NovaFonte(string nome, AudioClip clipe, float volume)
        {
            GameObject go = new GameObject(nome);
            go.transform.SetParent(raiz.transform, false);
            AudioSource fonte = go.AddComponent<AudioSource>();
            fonte.clip = clipe;
            fonte.loop = true;
            fonte.playOnAwake = false;
            fonte.spatialBlend = 0f;
            fonte.volume = volume;
            return fonte;
        }

        /// <summary>Alarme de segurança: dois tons alternando rápido.</summary>
        private AudioClip CriarClipeAlarme()
        {
            const int taxa = 44100;
            const float bloco = 0.125f;
            float[] dados = new float[taxa];
            float fase = 0f;
            for (int i = 0; i < dados.Length; i++)
            {
                float t = (float)i / taxa;
                float freq = ((int)(t / bloco)) % 2 == 0 ? 1040f : 780f;
                fase += 2f * Mathf.PI * freq / taxa;
                float seno = Mathf.Sin(fase);
                float onda = 0.5f * Mathf.Sign(seno) + 0.5f * seno;
                float local = (t % bloco) / bloco;
                float env = Mathf.Clamp01(local * 20f) * Mathf.Clamp01((1f - local) * 20f);
                dados[i] = onda * env * 0.3f;
            }
            AudioClip clipe = AudioClip.Create("alarme_derrota", dados.Length, 1, taxa, false);
            clipe.SetData(dados, 0);
            criados.Add(clipe);
            return clipe;
        }

        /// <summary>Sirene de viatura: o tom sobe e desce.</summary>
        private AudioClip CriarClipeSirene()
        {
            const int taxa = 44100;
            const float duracao = 2.4f;
            float[] dados = new float[(int)(taxa * duracao)];
            float fase = 0f;
            for (int i = 0; i < dados.Length; i++)
            {
                float t = (float)i / taxa;
                float freq = 650f + 450f * (0.5f - 0.5f * Mathf.Cos(2f * Mathf.PI * t / duracao));
                fase += 2f * Mathf.PI * freq / taxa;
                float onda = Mathf.Sin(fase) + 0.3f * Mathf.Sin(2f * fase);
                float borda = Mathf.Clamp01(t * 50f) * Mathf.Clamp01((duracao - t) * 50f);
                dados[i] = onda * borda * 0.25f;
            }
            AudioClip clipe = AudioClip.Create("sirene_derrota", dados.Length, 1, taxa, false);
            clipe.SetData(dados, 0);
            criados.Add(clipe);
            return clipe;
        }

        // ---------------------------------------------------------------- helpers de UI (mesmo estilo do MenuBuilder)

        private Texture2D Gradiente(bool horizontal)
        {
            int n = 128;
            Texture2D tex = new Texture2D(horizontal ? n : 1, horizontal ? 1 : n, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            for (int i = 0; i < n; i++)
            {
                float k = (float)i / (n - 1);
                float a = (1f - k) * (1f - k);   // opaco no começo (esquerda/baixo), some no fim
                tex.SetPixel(horizontal ? i : 0, horizontal ? 0 : i, new Color(1f, 1f, 1f, a));
            }
            tex.Apply();
            criados.Add(tex);
            return tex;
        }

        private static RectTransform NovaUI(string nome, Transform pai)
        {
            GameObject go = new GameObject(nome, typeof(RectTransform));
            go.transform.SetParent(pai, false);
            return go.GetComponent<RectTransform>();
        }

        private static void Esticar(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        private static void Colocar(RectTransform rt, Vector2 ancora, Vector2 pivo, Vector2 pos, Vector2 tamanho)
        {
            rt.anchorMin = ancora;
            rt.anchorMax = ancora;
            rt.pivot = pivo;
            rt.anchoredPosition = pos;
            rt.sizeDelta = tamanho;
        }

        private static void AncorarLateral(RectTransform rt, bool esquerda)
        {
            rt.anchorMin = new Vector2(esquerda ? 0f : 0.55f, 0f);
            rt.anchorMax = new Vector2(esquerda ? 0.45f : 1f, 1f);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        private static Image NovaImagem(string nome, Transform pai, Color cor)
        {
            RectTransform rt = NovaUI(nome, pai);
            Image img = rt.gameObject.AddComponent<Image>();
            img.color = cor;
            img.raycastTarget = false;
            return img;
        }

        private static RawImage NovaRaw(string nome, Transform pai, Texture textura, Color cor)
        {
            RectTransform rt = NovaUI(nome, pai);
            RawImage img = rt.gameObject.AddComponent<RawImage>();
            img.texture = textura;
            img.color = cor;
            img.raycastTarget = false;
            return img;
        }

        private static TextMeshProUGUI NovoTexto(string nome, Transform pai, string texto, float tamanho, Color cor,
            TextAlignmentOptions alinhamento, FontStyles estilo = FontStyles.Normal)
        {
            RectTransform rt = NovaUI(nome, pai);
            TextMeshProUGUI t = rt.gameObject.AddComponent<TextMeshProUGUI>();
            t.text = texto;
            t.fontSize = tamanho;
            t.color = cor;
            t.alignment = alinhamento;
            t.fontStyle = estilo;
            t.raycastTarget = false;
            t.textWrappingMode = TextWrappingModes.Normal;
            return t;
        }

        private static RectTransform NovaCaixa(string nome, Transform pai, Vector2 tamanho)
        {
            RectTransform rt = NovaUI(nome, pai);
            Colocar(rt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, tamanho);
            Image img = rt.gameObject.AddComponent<Image>();
            img.color = Navy;
            Outline ol = rt.gameObject.AddComponent<Outline>();
            ol.effectColor = Blue;
            ol.effectDistance = new Vector2(4f, -4f);
            return rt;
        }

        private static Button NovoBotao(string nome, Transform pai, string rotulo, Vector2 tamanho)
        {
            RectTransform rt = NovaUI(nome, pai);
            rt.sizeDelta = tamanho;

            Image img = rt.gameObject.AddComponent<Image>();
            img.color = Navy;

            Outline ol = rt.gameObject.AddComponent<Outline>();
            ol.effectColor = Blue;
            ol.effectDistance = new Vector2(3f, -3f);

            Button btn = rt.gameObject.AddComponent<Button>();
            btn.targetGraphic = img;
            ColorBlock cb = btn.colors;
            cb.normalColor = Color.white;
            cb.highlightedColor = Color.white;
            cb.selectedColor = Color.white;
            cb.pressedColor = new Color(0.7f, 0.7f, 0.7f, 1f);
            cb.disabledColor = new Color(1f, 1f, 1f, 0.4f);
            btn.colors = cb;

            LayoutElement le = rt.gameObject.AddComponent<LayoutElement>();
            le.preferredWidth = tamanho.x;
            le.preferredHeight = tamanho.y;

            TextMeshProUGUI txt = NovoTexto("Texto", rt, rotulo, 42, Color.white, TextAlignmentOptions.Center, FontStyles.Bold);
            Esticar(txt.rectTransform);

            rt.gameObject.AddComponent<ButtonHoverFX>();   // cresce e acende em amarelo, como no menu
            return btn;
        }
    }
}
