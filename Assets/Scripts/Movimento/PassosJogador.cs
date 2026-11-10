using UnityEngine;

/// <summary>
/// Toca sons de passos enquanto o personagem se move.
/// Coloque no objeto do jogador, junto com um AudioSource.
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class PassosJogador : MonoBehaviour
{
    [Header("Sons")]
    [Tooltip("Coloque as variações; o script sorteia sem repetir o mesmo seguido")]
    [SerializeField] private AudioClip[] sonsDePassos;
    [Range(0f, 1f)] [SerializeField] private float volume = 0.6f;
    [Tooltip("Variação aleatória do tom, para os passos não soarem idênticos")]
    [SerializeField] private Vector2 variacaoDeTom = new Vector2(0.92f, 1.08f);

    [Header("Ritmo")]
    [Tooltip("Tempo entre um passo e outro, em segundos")]
    [SerializeField] private float intervaloEntrePassos = 0.4f;
    [Tooltip("Abaixo dessa velocidade o personagem é considerado parado")]
    [SerializeField] private float velocidadeMinima = 0.1f;

    private AudioSource _fonte;
    private Rigidbody2D _rb;
    private Vector3 _ultimaPosicao;
    private float _temporizador;
    private int _ultimoIndice = -1;

    private void Awake()
    {
        _fonte = GetComponent<AudioSource>();
        _fonte.playOnAwake = false;
        _fonte.loop = false;
        _rb = GetComponent<Rigidbody2D>();
        _ultimaPosicao = transform.position;
    }

    private float VelocidadeAtual(float dt)
    {
        // Com Rigidbody2D, a posição só muda nos passos de física; a velocidade é mais confiável.
        if (_rb != null)
        {
#if UNITY_6000_0_OR_NEWER
            return _rb.linearVelocity.magnitude;
#else
            return _rb.velocity.magnitude;
#endif
        }
        float v = (transform.position - _ultimaPosicao).magnitude / dt;
        _ultimaPosicao = transform.position;
        return v;
    }

    private void Update()
    {
        float dt = Time.deltaTime;
        if (dt <= 0f) return; // jogo pausado

        float velocidade = VelocidadeAtual(dt);

        if (velocidade < velocidadeMinima)
        {
            _temporizador = 0f;   // parado: o primeiro passo toca assim que voltar a andar
            return;
        }

        _temporizador -= dt;
        if (_temporizador <= 0f)
        {
            TocarPasso();
            _temporizador = intervaloEntrePassos;
        }
    }

    private void TocarPasso()
    {
        if (sonsDePassos == null || sonsDePassos.Length == 0) return;

        int indice = Random.Range(0, sonsDePassos.Length);
        if (sonsDePassos.Length > 1 && indice == _ultimoIndice)
            indice = (indice + 1) % sonsDePassos.Length;
        _ultimoIndice = indice;

        _fonte.pitch = Random.Range(variacaoDeTom.x, variacaoDeTom.y);
        _fonte.PlayOneShot(sonsDePassos[indice], volume);
    }
}