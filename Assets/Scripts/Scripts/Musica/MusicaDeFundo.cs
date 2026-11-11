using System.Collections;
using UnityEngine;

/// <summary>
/// Música de fundo em loop durante o jogo todo (Protocolo: Biblioteca).
/// Coloque em um objeto vazio na PRIMEIRA cena do jogo. Ele continua tocando ao trocar de cena
/// e, se a cena for aberta de novo, o objeto duplicado se destrói sozinho (não toca duas músicas).
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class MusicaDeFundo : MonoBehaviour
{
    public static MusicaDeFundo Instancia { get; private set; }

    [Header("Música")]
    [SerializeField] private AudioClip musica;
    [Range(0f, 1f)] [SerializeField] private float volume = 0.4f;
    [Tooltip("Segundos para o volume subir ao começar (0 = começa direto)")]
    [SerializeField] private float duracaoFadeIn = 2f;

    [Header("Controle")]
    [SerializeField] private bool tocarAoIniciar = true;
    [SerializeField] private bool persistirEntreCenas = true;

    private AudioSource _fonte;
    private Coroutine _fade;
    private bool _duplicado;

    public bool Tocando => _fonte != null && _fonte.isPlaying;

    private void Awake()
    {
        if (Instancia != null && Instancia != this)
        {
            _duplicado = true;
            Destroy(gameObject);
            return;
        }
        Instancia = this;
        if (persistirEntreCenas) DontDestroyOnLoad(gameObject);

        _fonte = GetComponent<AudioSource>();
        _fonte.clip = musica;
        _fonte.loop = true;
        _fonte.playOnAwake = false;
        _fonte.spatialBlend = 0f;   // 2D: o volume não depende da distância
    }

    private void Start()
    {
        if (_duplicado) return;
        if (tocarAoIniciar) Tocar();
    }

    private void OnDestroy()
    {
        if (Instancia == this) Instancia = null;
    }

    // ---------------------------------------------------------------- API

    public void Tocar()
    {
        if (musica == null)
        {
            Debug.LogWarning("MusicaDeFundo: nenhuma música atribuída no Inspector.");
            return;
        }
        if (_fonte.isPlaying) return;

        _fonte.volume = duracaoFadeIn > 0f ? 0f : volume;
        _fonte.Play();
        if (duracaoFadeIn > 0f) IniciarFade(volume, duracaoFadeIn, false);
    }

    /// <summary>Para a música com fade-out (ex.: ao chegar nos finais do jogo).</summary>
    public void Parar(float duracaoFade = 1.5f)
    {
        if (!_fonte.isPlaying) return;
        IniciarFade(0f, duracaoFade, true);
    }

    /// <summary>Muda o volume suavemente (ex.: abaixar durante um diálogo importante).</summary>
    public void DefinirVolume(float novoVolume, float duracaoFade = 0.5f)
    {
        IniciarFade(Mathf.Clamp01(novoVolume), duracaoFade, false);
    }

    // ---------------------------------------------------------------- fade

    private void IniciarFade(float alvo, float duracao, bool pararNoFim)
    {
        if (_fade != null) StopCoroutine(_fade);
        _fade = StartCoroutine(Fade(alvo, duracao, pararNoFim));
    }

    private IEnumerator Fade(float alvo, float duracao, bool pararNoFim)
    {
        float inicio = _fonte.volume;
        float t = 0f;
        while (t < duracao)
        {
            t += Time.unscaledDeltaTime;          // funciona mesmo com o jogo pausado
            _fonte.volume = Mathf.Lerp(inicio, alvo, t / duracao);
            yield return null;
        }
        _fonte.volume = alvo;
        if (pararNoFim) _fonte.Stop();
        _fade = null;
    }
}
