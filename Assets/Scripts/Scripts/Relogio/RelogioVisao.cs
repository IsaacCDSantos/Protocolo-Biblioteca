using TMPro;
using UnityEngine;
using UnityEngine.UI;
using ProtocoloBiblioteca.Dialogos;
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Visão "em primeira pessoa" do relógio da biblioteca.
/// Fica no mesmo objeto da InteracaoNarrativa do relógio: ao apertar E perto dele, aparece (com fade)
/// uma imagem da parede com o relógio de frente para o personagem, que fica parado.
/// Os ponteiros acompanham o TempoDoJogo (0h até 6h em 30 minutos) e NÃO podem ser mexidos.
/// Apertar E de novo (ou Esc) fecha a visão e libera o personagem. O tempo do jogo nunca é pausado.
/// </summary>
public class RelogioVisao : MonoBehaviour
{
    [Header("Imagens da visão aproximada")]
    [Tooltip("Parede com o mostrador SEM ponteiros")]
    [SerializeField] private Sprite parede;
    [SerializeField] private Sprite ponteiroHora;
    [SerializeField] private Sprite ponteiroMinuto;
    [Tooltip("Centro do mostrador na imagem da parede, em pixels (origem no canto superior esquerdo)")]
    [SerializeField] private Vector2 centroDoMostradorNaImagem = new Vector2(837.3f, 240f);
    [SerializeField, Min(0.05f)] private float duracaoDoFade = 0.3f;

    private SistemaDialogo sistema;
    private bool ativo;            // visão aberta (ou abrindo)
    private float alfa;            // 0 = invisível, 1 = totalmente visível
    private GameObject raiz;
    private CanvasGroup grupo;
    private RectTransform cena;    // contém a imagem e os ponteiros, na escala da tela
    private RectTransform hora;
    private RectTransform minuto;

    private void Start()
    {
        sistema = FindFirstObjectByType<SistemaDialogo>();
    }

    private void OnDestroy()
    {
        if ((ativo || alfa > 0f) && sistema != null) sistema.Sequencia = false;
    }

    /// <summary>Chamado pela InteracaoNarrativa quando o jogador aperta E perto do relógio.</summary>
    public void Entrar()
    {
        if (ativo || alfa > 0f || parede == null) return;
        if (raiz == null) ConstruirInterface();

        ativo = true;
        raiz.SetActive(true);
        AtualizarLayout();
        AtualizarPonteiros();
        if (sistema != null) sistema.Sequencia = true;   // trava o personagem e esconde as indicações
    }

    public void Sair()
    {
        ativo = false;
    }

    private void Update()
    {
        if (!ativo && alfa <= 0f) return;

        alfa = Mathf.MoveTowards(alfa, ativo ? 1f : 0f, Time.unscaledDeltaTime / duracaoDoFade);
        grupo.alpha = alfa;

        if (ativo && (EntradaDialogo.ConsumirE() || EscApertado())) Sair();

        AtualizarLayout();
        AtualizarPonteiros();

        if (!ativo && alfa <= 0f)
        {
            raiz.SetActive(false);
            if (sistema != null) sistema.Sequencia = false;   // libera o personagem
        }
    }

    // ---------------------------------------------------------------- interface

    private void ConstruirInterface()
    {
        raiz = new GameObject("VisaoDoRelogio", typeof(Canvas), typeof(CanvasGroup));
        raiz.transform.SetParent(transform, false);
        Canvas canvas = raiz.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 31000;            // abaixo do fade das portas (32000)
        grupo = raiz.GetComponent<CanvasGroup>();
        grupo.alpha = 0f;
        grupo.blocksRaycasts = false;
        grupo.interactable = false;

        // fundo preto para as bordas, caso a tela não seja 16:9
        RectTransform fundo = NovaImagem("Fundo", raiz.transform, null, new Color(0f, 0f, 0f, 1f));
        fundo.anchorMin = Vector2.zero;
        fundo.anchorMax = Vector2.one;
        fundo.offsetMin = fundo.offsetMax = Vector2.zero;

        cena = new GameObject("Cena", typeof(RectTransform)).GetComponent<RectTransform>();
        cena.SetParent(raiz.transform, false);
        cena.anchorMin = cena.anchorMax = cena.pivot = new Vector2(0.5f, 0.5f);
        cena.sizeDelta = parede.rect.size;

        RectTransform imagemParede = NovaImagem("Parede", cena, parede, Color.white);
        imagemParede.anchorMin = Vector2.zero;
        imagemParede.anchorMax = Vector2.one;
        imagemParede.offsetMin = imagemParede.offsetMax = Vector2.zero;

        // posição do centro do mostrador em relação ao centro da imagem (y da imagem cresce para baixo)
        Vector2 tamanho = parede.rect.size;
        Vector2 centro = new Vector2(centroDoMostradorNaImagem.x - tamanho.x * 0.5f,
                                     tamanho.y * 0.5f - centroDoMostradorNaImagem.y);
        hora = CriarPonteiro("PonteiroHora", ponteiroHora, centro);
        minuto = CriarPonteiro("PonteiroMinuto", ponteiroMinuto, centro);

        // dica na parte de baixo da tela
        GameObject dicaGo = new GameObject("Dica", typeof(RectTransform));
        dicaGo.transform.SetParent(raiz.transform, false);
        RectTransform dicaRect = (RectTransform)dicaGo.transform;
        dicaRect.anchorMin = new Vector2(0f, 0f);
        dicaRect.anchorMax = new Vector2(1f, 0f);
        dicaRect.pivot = new Vector2(0.5f, 0f);
        dicaRect.anchoredPosition = new Vector2(0f, 28f);
        dicaRect.sizeDelta = new Vector2(0f, 48f);
        TextMeshProUGUI dica = dicaGo.AddComponent<TextMeshProUGUI>();
        dica.text = "<color=#7FD6FF>[E]</color> Sair";
        dica.alignment = TextAlignmentOptions.Center;
        dica.fontSize = 28f;
        dica.fontStyle = FontStyles.Bold;
        dica.color = new Color(0.9f, 0.96f, 1f, 1f);
        dica.raycastTarget = false;

        raiz.SetActive(false);
    }

    private static RectTransform NovaImagem(string nome, Transform pai, Sprite sprite, Color cor)
    {
        GameObject go = new GameObject(nome, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(pai, false);
        Image imagem = go.GetComponent<Image>();
        imagem.sprite = sprite;
        imagem.color = cor;
        imagem.raycastTarget = false;
        return (RectTransform)go.transform;
    }

    private RectTransform CriarPonteiro(string nome, Sprite sprite, Vector2 posicao)
    {
        RectTransform rt = NovaImagem(nome, cena, sprite, sprite != null ? Color.white : Color.clear);
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = posicao;
        rt.sizeDelta = sprite != null ? sprite.rect.size : Vector2.zero;
        return rt;
    }

    /// <summary>A imagem cabe inteira na tela, mantendo a proporção.</summary>
    private void AtualizarLayout()
    {
        Vector2 t = parede.rect.size;
        float escala = Mathf.Min(Screen.width / t.x, Screen.height / t.y);
        cena.localScale = new Vector3(escala, escala, 1f);
    }

    /// <summary>Ponteiros seguem o horário do jogo (0h a 6h), sem interação do jogador.</summary>
    private void AtualizarPonteiros()
    {
        float m = TempoDoJogo.HorarioExato;
        hora.localRotation = Quaternion.Euler(0f, 0f, -(m % 720f) * 0.5f);
        minuto.localRotation = Quaternion.Euler(0f, 0f, -(m % 60f) * 6f);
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
