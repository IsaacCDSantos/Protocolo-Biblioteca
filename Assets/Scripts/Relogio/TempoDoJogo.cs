using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

/// <summary>
/// Controla o tempo do jogo (Protocolo: Biblioteca).
/// Por padrão: o jogo começa à 0h00 e o prazo é 6h00, e esse período passa em 30 minutos reais.
/// Qualquer elemento (relógio, HUD, terminal da BIA) lê o horário daqui por TempoDoJogo.Instancia.
/// </summary>
public class TempoDoJogo : MonoBehaviour
{
    public static TempoDoJogo Instancia { get; private set; }

    [Header("Duração")]
    [Tooltip("Quantos minutos REAIS levam do horário inicial até o limite")]
    [SerializeField] private float duracaoRealMinutos = 30f;

    [Header("Horário dentro do jogo")]
    [SerializeField] private int horaInicial = 0;
    [SerializeField] private int minutoInicial = 0;
    [Tooltip("Prazo final (o amanhecer)")]
    [SerializeField] private int horaLimite = 6;
    [SerializeField] private int minutoLimite = 0;

    [Header("Controle")]
    [SerializeField] private bool iniciarAutomaticamente = true;
    [Tooltip("Só para testes: 1 = normal, 20 = 20 vezes mais rápido")]
    [SerializeField] private float multiplicadorDeTeste = 1f;
    [Tooltip("Mostra o horário na tela durante os testes. Desmarque na versão final.")]
    [SerializeField] private bool mostrarDebug = true;

    [Header("Eventos")]
    public UnityEvent aoEsgotar;   // chegou às 6h: condição de falha / finais 3 e 4

    private float _decorridos;     // minutos de jogo já passados
    private float _totalMinutos;   // minutos de jogo entre o início e o limite
    private int _inicioMin;
    private bool _rodando;
    private bool _esgotado;
    private int _pausas;

    // ---------------------------------------------------------------- leitura

    public bool Esgotado => _esgotado;
    public bool Rodando => _rodando && _pausas == 0 && !_esgotado;

    /// <summary>Horário atual do jogo em minutos desde 0h00 (0 a 1439).</summary>
    public int MinutosDoDia => Mathf.FloorToInt((_inicioMin + _decorridos) % 1440f);
    /// <summary>Horário do jogo em minutos com fração (para os ponteiros girarem de forma contínua).</summary>
    public float MinutosDoDiaExatos => (_inicioMin + _decorridos) % 1440f;

    /// <summary>Horário exato atual do jogo (0 se não houver TempoDoJogo na cena).</summary>
    public static float HorarioExato => Instancia != null ? Instancia.MinutosDoDiaExatos : 0f;

    public int HoraAtual => MinutosDoDia / 60;
    public int MinutoAtual => MinutosDoDia % 60;

    /// <summary>0 no começo, 1 quando o tempo acaba.</summary>
    public float Progresso => Mathf.Clamp01(_decorridos / _totalMinutos);

    public float MinutosDeJogoRestantes => Mathf.Max(0f, _totalMinutos - _decorridos);

    /// <summary>Quanto tempo REAL ainda resta ao jogador, em segundos.</summary>
    public float SegundosReaisRestantes => MinutosDeJogoRestantes / MinutosDeJogoPorSegundoReal;

    private float MinutosDeJogoPorSegundoReal =>
        (_totalMinutos / (duracaoRealMinutos * 60f)) * Mathf.Max(0.01f, multiplicadorDeTeste);

    // ---------------------------------------------------------------- ciclo de vida

    private void Awake()
    {
        if (Instancia != null && Instancia != this) { Destroy(gameObject); return; }
        Instancia = this;
        // O relógio do jogo atravessa as trocas de cena (biblioteca <-> SalaBIA) sem reiniciar.
        if (transform.parent == null) DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += AoCarregarCena;

        _inicioMin = horaInicial * 60 + minutoInicial;
        int limiteMin = horaLimite * 60 + minutoLimite;
        _totalMinutos = limiteMin - _inicioMin;
        if (_totalMinutos <= 0f) _totalMinutos += 1440f;   // limite no dia seguinte

        _rodando = iniciarAutomaticamente;
    }

    private void OnDestroy()
    {
        if (Instancia == this)
        {
            Instancia = null;
            SceneManager.sceneLoaded -= AoCarregarCena;
        }
    }

    // Voltar ao menu encerra a partida: o próximo "Jogar" cria um tempo novo.
    private void AoCarregarCena(Scene cena, LoadSceneMode modo)
    {
        if (cena.name == "MainMenu") Destroy(gameObject);
    }

    private void Update()
    {
        if (!Rodando) return;

        _decorridos += Time.deltaTime * MinutosDeJogoPorSegundoReal;

        if (_decorridos >= _totalMinutos)
        {
            _decorridos = _totalMinutos;
            _esgotado = true;
            aoEsgotar?.Invoke();
        }
    }

    // ---------------------------------------------------------------- controle

    public void Iniciar() { _rodando = true; }

    /// <summary>Pausas se acumulam: dois sistemas pausando exigem duas retomadas.</summary>
    public void Pausar() { _pausas++; }

    public void Retomar() { _pausas = Mathf.Max(0, _pausas - 1); }

    public void Reiniciar()
    {
        _decorridos = 0f;
        _esgotado = false;
        _pausas = 0;
        _rodando = true;
    }

    // ---------------------------------------------------------------- debug

    private void OnGUI()
    {
        if (!mostrarDebug) return;

        var estilo = new GUIStyle(GUI.skin.label) { fontSize = 18, fontStyle = FontStyle.Bold };
        estilo.normal.textColor = Color.white;

        int seg = Mathf.CeilToInt(SegundosReaisRestantes);
        string texto = _esgotado
            ? "TEMPO ESGOTADO"
            : $"Hora no jogo: {HoraAtual:00}:{MinutoAtual:00}   |   Restante (tempo real): {seg / 60:00}:{seg % 60:00}"
              + (_pausas > 0 ? "   [PAUSADO]" : "");
        GUI.Label(new Rect(12, 8, 700, 30), texto, estilo);
    }
}
