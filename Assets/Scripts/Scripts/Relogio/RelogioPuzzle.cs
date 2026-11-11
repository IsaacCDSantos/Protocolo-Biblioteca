using System.Collections;
using UnityEngine;
using UnityEngine.Events;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Lógica do puzzle do relógio (Protocolo: Biblioteca).
/// - O jogador arrasta o ponteiro dos minutos com o mouse; o ponteiro das horas acompanha como num relógio real.
/// - Ao confirmar (Enter ou Confirmar()), o horário é comparado com o correto.
/// - Acertou: compartimento abre e o fragmento da BIA aparece.
/// - Errou: o relógio treme e é disparado o evento aoErrar (use para a BIA dar uma dica).
/// A interação com o personagem fica para depois: basta chamar AbrirPuzzle() / FecharPuzzle().
/// </summary>
public class RelogioPuzzle : MonoBehaviour
{
    [Header("Referências (ponteiros giram pelo centro do sprite)")]
    [SerializeField] private Transform ponteiroHora;
    [SerializeField] private Transform ponteiroMinuto;
    [Tooltip("Centro do mostrador. Se vazio, usa este objeto.")]
    [SerializeField] private Transform centro;
    [SerializeField] private Camera cameraPrincipal;

    [Header("Horários")]
    [Tooltip("Horário em que o relógio está parado (1 a 12 / 0 a 59)")]
    [SerializeField] private int horaInicial = 4;
    [SerializeField] private int minutoInicial = 20;
    [Tooltip("Horário correto da solução")]
    [SerializeField] private int horaCorreta = 3;
    [SerializeField] private int minutoCorreto = 42;
    [Tooltip("Tolerância em minutos (0 = exato)")]
    [SerializeField] private int toleranciaMinutos = 0;
    [Tooltip("De quantos em quantos minutos o ponteiro \"encaixa\"")]
    [Range(1, 10)] [SerializeField] private int passoMinutos = 1;

    [Header("Arraste")]
    [Tooltip("Distância mínima/máxima do centro (em unidades do mundo) para começar a arrastar")]
    [SerializeField] private float raioMinimoArraste = 0.3f;
    [SerializeField] private float raioMaximoArraste = 2.5f;
    [SerializeField] private bool confirmarAoSoltar = false;
    [SerializeField] private bool fecharComEsc = true;

    [Header("Compartimento secreto")]
    [SerializeField] private SpriteRenderer compartimento;
    [SerializeField] private Sprite spriteFechado;
    [SerializeField] private Sprite spriteAberto;
    [Tooltip("Objeto do fragmento (começa desativado)")]
    [SerializeField] private GameObject fragmento;
    [SerializeField] private float atrasoAbertura = 0.5f;

    [Header("Relógio funcionando (depois de resolvido)")]
    [Tooltip("Velocidade com que os ponteiros vão até a hora do jogo (graus por segundo)")]
    [SerializeField] private float velocidadePonteiros = 240f;
    [Tooltip("Marque para o tempo do jogo parar enquanto o puzzle está aberto")]
    [SerializeField] private bool pausarTempoDuranteOPuzzle = false;

    [Header("Áudio (opcional)")]
    [SerializeField] private AudioSource fonteAudio;
    [SerializeField] private AudioClip somTique;
    [SerializeField] private AudioClip somErro;
    [SerializeField] private AudioClip somAcerto;
    [SerializeField] private AudioClip somAbrir;

    [Header("Teste")]
    [Tooltip("Abre o puzzle ao iniciar a cena, para testar sem o personagem")]
    [SerializeField] private bool abrirAoIniciar = true;

    [Header("Eventos (ligue no Inspector)")]
    public UnityEvent aoAbrir;                 // ex.: travar o movimento do jogador
    public UnityEvent aoFechar;                // ex.: liberar o movimento
    public UnityEvent<int> aoErrar;            // recebe o número de tentativas erradas
    public UnityEvent aoResolver;              // ex.: BIA comenta, liberar progresso
    public UnityEvent aoColetarFragmento;      // ex.: restaurar o Fragmento 1 no painel da BIA

    private int _hora;      // 0 a 11 (12h = 0)
    private int _minuto;    // 0 a 59
    private bool _ativo;
    private bool _arrastando;
    private bool _resolvido;
    private bool _fragmentoColetado;
    private int _tentativas;
    private bool _seguindoTempo;
    private int _ultimoMinutoTocado = -1;
    private bool _pausouTempo;
    private float _angHora;
    private float _angMin;

    public bool Resolvido => _resolvido;
    public bool Ativo => _ativo;
    public int Tentativas => _tentativas;
    public bool FragmentoDisponivel => _resolvido && fragmento != null && fragmento.activeSelf && !_fragmentoColetado;

    // ---------------------------------------------------------------- ciclo de vida

    private void Awake()
    {
        if (centro == null) centro = transform;
        if (cameraPrincipal == null) cameraPrincipal = Camera.main;
    }

    private void Start()
    {
        DefinirHorario(horaInicial, minutoInicial);
        if (compartimento != null && spriteFechado != null) compartimento.sprite = spriteFechado;
        if (fragmento != null) fragmento.SetActive(false);
        if (abrirAoIniciar) AbrirPuzzle();
    }

    private void Update()
    {
        if (_resolvido)
        {
            if (_seguindoTempo) SeguirTempo();
            return;
        }
        if (!_ativo) return;

        if (FecharApertado() && fecharComEsc) { FecharPuzzle(); return; }

        if (MouseApertou() && PontoDentroDoDial()) _arrastando = true;

        if (_arrastando && MouseSegurando()) AtualizarPeloMouse();

        if (_arrastando && MouseSoltou())
        {
            _arrastando = false;
            if (confirmarAoSoltar) Confirmar();
        }

        if (ConfirmarApertado()) Confirmar();
    }

    // ---------------------------------------------------------------- API pública

    /// <summary>Chame quando o jogador interagir com o relógio.</summary>
    public void AbrirPuzzle()
    {
        if (_ativo || _resolvido) return;
        _ativo = true;
        PausarTempo();
        aoAbrir?.Invoke();
    }

    /// <summary>Chame ao sair do puzzle (botão fechar, Esc, etc.).</summary>
    public void FecharPuzzle()
    {
        if (!_ativo) return;
        _ativo = false;
        _arrastando = false;
        RetomarTempo();
        aoFechar?.Invoke();
    }

    /// <summary>Compara o horário atual com a solução. Pode ser ligado a um botão de UI.</summary>
    public void Confirmar()
    {
        if (!_ativo || _resolvido) return;

        if (HorarioCorreto())
        {
            StartCoroutine(SequenciaResolvido());
        }
        else
        {
            _tentativas++;
            Tocar(somErro);
            StartCoroutine(Tremer(0.3f, 0.06f));
            aoErrar?.Invoke(_tentativas);
        }
    }

    /// <summary>Chame quando o jogador pegar o fragmento (interação com E, por exemplo).</summary>
    public void ColetarFragmento()
    {
        if (!FragmentoDisponivel) return;
        _fragmentoColetado = true;
        fragmento.SetActive(false);
        aoColetarFragmento?.Invoke();
    }

    public void DefinirHorario(int hora, int minuto)
    {
        _hora = ((hora % 12) + 12) % 12;
        _minuto = ((minuto % 60) + 60) % 60;
        AtualizarPonteiros();
    }

    // ---------------------------------------------------------------- lógica

    private bool HorarioCorreto()
    {
        int atual = _hora * 60 + _minuto;
        int alvo = (horaCorreta % 12) * 60 + minutoCorreto;
        int diferenca = Mathf.Abs(atual - alvo);
        diferenca = Mathf.Min(diferenca, 720 - diferenca); // 12h é circular
        return diferenca <= toleranciaMinutos;
    }

    private void AtualizarPeloMouse()
    {
        Vector2 dir = DirecaoDoMouse();
        if (dir.sqrMagnitude < 0.0025f) return; // muito perto do centro: ignora

        // ângulo no sentido horário a partir do 12 (0 a 360)
        float angulo = Mathf.Atan2(dir.x, dir.y) * Mathf.Rad2Deg;
        if (angulo < 0f) angulo += 360f;

        int novoMinuto = Mathf.RoundToInt(angulo / 6f / passoMinutos) * passoMinutos;
        if (novoMinuto >= 60) novoMinuto -= 60;
        if (novoMinuto == _minuto) return;

        // passou pelo 12: sobe ou desce uma hora
        if (_minuto >= 45 && novoMinuto <= 15) _hora = (_hora + 1) % 12;
        else if (_minuto <= 15 && novoMinuto >= 45) _hora = (_hora + 11) % 12;

        _minuto = novoMinuto;
        AtualizarPonteiros();
        // sem som de tique durante o puzzle: o tique só começa depois de resolvido (ver SeguirTempo)
    }

    private void AtualizarPonteiros()
    {
        if (ponteiroMinuto != null)
            ponteiroMinuto.localRotation = Quaternion.Euler(0f, 0f, -_minuto * 6f);
        if (ponteiroHora != null)
            ponteiroHora.localRotation = Quaternion.Euler(0f, 0f, -(_hora * 30f + _minuto * 0.5f));
    }

    private bool PontoDentroDoDial()
    {
        float d = DirecaoDoMouse().magnitude;
        return d >= raioMinimoArraste && d <= raioMaximoArraste;
    }

    private Vector2 DirecaoDoMouse()
    {
        if (cameraPrincipal == null) return Vector2.zero;
        Vector2 tela = PosicaoMouse();
        float profundidade = Mathf.Abs(cameraPrincipal.transform.position.z - centro.position.z);
        Vector3 mundo = cameraPrincipal.ScreenToWorldPoint(new Vector3(tela.x, tela.y, profundidade));
        return (Vector2)(mundo - centro.position);
    }

    /// <summary>Depois de resolvido, os ponteiros acompanham a hora do TempoDoJogo.</summary>
    private void SeguirTempo()
    {
        TempoDoJogo tempo = TempoDoJogo.Instancia;
        if (tempo == null) return;

        int minutosDoDia = tempo.MinutosDoDia;            // inteiro: o ponteiro "bate" a cada minuto do jogo

        if (minutosDoDia != _ultimoMinutoTocado)          // som de tique a cada minuto do jogo
        {
            if (_ultimoMinutoTocado >= 0) Tocar(somTique);
            _ultimoMinutoTocado = minutosDoDia;
        }
        float alvoHora = (minutosDoDia % 720) * 0.5f;
        float alvoMin = (minutosDoDia % 60) * 6f;

        float passo = velocidadePonteiros * Time.deltaTime;
        _angHora = Mathf.MoveTowardsAngle(_angHora, alvoHora, passo);
        _angMin = Mathf.MoveTowardsAngle(_angMin, alvoMin, passo);

        if (ponteiroHora != null) ponteiroHora.localRotation = Quaternion.Euler(0f, 0f, -_angHora);
        if (ponteiroMinuto != null) ponteiroMinuto.localRotation = Quaternion.Euler(0f, 0f, -_angMin);
    }

    private void PausarTempo()
    {
        if (!pausarTempoDuranteOPuzzle || _pausouTempo || TempoDoJogo.Instancia == null) return;
        TempoDoJogo.Instancia.Pausar();
        _pausouTempo = true;
    }

    private void RetomarTempo()
    {
        if (!_pausouTempo) return;
        if (TempoDoJogo.Instancia != null) TempoDoJogo.Instancia.Retomar();
        _pausouTempo = false;
    }

    // ---------------------------------------------------------------- sequências

    private IEnumerator SequenciaResolvido()
    {
        _resolvido = true;
        _arrastando = false;
        Tocar(somAcerto);

        yield return new WaitForSeconds(atrasoAbertura);

        if (compartimento != null && spriteAberto != null) compartimento.sprite = spriteAberto;
        Tocar(somAbrir);
        if (fragmento != null) fragmento.SetActive(true);

        // o relógio "volta à vida": parte do horário acertado e vai até a hora do jogo
        _angHora = _hora * 30f + _minuto * 0.5f;
        _angMin = _minuto * 6f;
        _seguindoTempo = true;

        FecharPuzzle();            // libera o jogador (dispara aoFechar)
        aoResolver?.Invoke();
    }

    private IEnumerator Tremer(float duracao, float intensidade)
    {
        Vector3 origem = transform.localPosition;
        float t = 0f;
        while (t < duracao)
        {
            t += Time.deltaTime;
            Vector2 desvio = Random.insideUnitCircle * intensidade * (1f - t / duracao);
            transform.localPosition = origem + (Vector3)desvio;
            yield return null;
        }
        transform.localPosition = origem;
    }

    private void Tocar(AudioClip clip)
    {
        if (fonteAudio != null && clip != null) fonteAudio.PlayOneShot(clip);
    }

    // ---------------------------------------------------------------- entrada (Input System novo ou antigo)

    private static Vector2 PosicaoMouse()
    {
#if ENABLE_INPUT_SYSTEM
        return Mouse.current != null ? Mouse.current.position.ReadValue() : Vector2.zero;
#else
        return Input.mousePosition;
#endif
    }

    private static bool MouseApertou()
    {
#if ENABLE_INPUT_SYSTEM
        return Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
#else
        return Input.GetMouseButtonDown(0);
#endif
    }

    private static bool MouseSegurando()
    {
#if ENABLE_INPUT_SYSTEM
        return Mouse.current != null && Mouse.current.leftButton.isPressed;
#else
        return Input.GetMouseButton(0);
#endif
    }

    private static bool MouseSoltou()
    {
#if ENABLE_INPUT_SYSTEM
        return Mouse.current != null && Mouse.current.leftButton.wasReleasedThisFrame;
#else
        return Input.GetMouseButtonUp(0);
#endif
    }

    private static bool ConfirmarApertado()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.enterKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.Return);
#endif
    }

    private static bool FecharApertado()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.Escape);
#endif
    }

    // ---------------------------------------------------------------- ajuda visual no editor

    private void OnDrawGizmosSelected()
    {
        Vector3 c = centro != null ? centro.position : transform.position;
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(c, raioMaximoArraste);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(c, raioMinimoArraste);
    }
}
