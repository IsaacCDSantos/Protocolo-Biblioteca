using System.Collections;
using UnityEngine;

namespace ProtocoloBiblioteca.Dialogos
{
    [DefaultExecutionOrder(-90)]
    public class AberturaBiblioteca : MonoBehaviour
    {
        public Sprite poseDormindo;
        public Vector2 posicaoSentado = new Vector2(8.4234f, -1.0951f);
        public Vector2 posicaoEmPe = new Vector2(6.7219f, -1.1689f);
        [SerializeField, Min(0.01f)] private float escalaPoseDormindo = 0.92f;
        private SistemaDialogo sistema;
        private Movimento jogador;
        private SpriteRenderer visual;
        private Animator animador;
        private Rigidbody2D corpo;
        private Sprite original;
        private Vector3 escalaOriginal;
        private bool animadorAtivo, simulacaoOriginal, finalizada;

        private void Awake()
        {
            sistema = GetComponent<SistemaDialogo>();
            // Chegar na sala principal por uma porta significa que a abertura já aconteceu:
            // o Paulo não deita de novo nem repete os diálogos iniciais.
            if (ProtocoloBiblioteca.Transicao.GerenciadorDeTransicao.Ocupado) EstadoNarrativo.Acordou = true;
            if (!EstadoNarrativo.Acordou) sistema.Sequencia = true;
        }

        private IEnumerator Start()
        {
            if (EstadoNarrativo.Acordou) yield break;
            jogador = FindFirstObjectByType<Movimento>();
            if (jogador == null) { sistema.Sequencia = false; yield break; }
            visual = jogador.GetComponent<SpriteRenderer>();
            animador = jogador.GetComponent<Animator>();
            corpo = jogador.GetComponent<Rigidbody2D>();
            original = visual.sprite;
            escalaOriginal = jogador.transform.localScale;
            animadorAtivo = animador != null && animador.enabled;
            if (animador != null) animador.enabled = false;
            if (corpo != null)
            {
                // A pose sentada ocupa o espaço da cadeira durante a abertura.
                simulacaoOriginal = corpo.simulated;
                corpo.simulated = false;
            }
            if (poseDormindo != null)
            {
                visual.sprite = poseDormindo;
                jogador.transform.localScale = new Vector3(escalaPoseDormindo, escalaPoseDormindo, escalaOriginal.z);
            }
            Posicionar(posicaoSentado);
            Vector3 inicio = jogador.transform.position;
            Vector3 escalaDormindo = jogador.transform.localScale;
            for (float tempo = 0f; tempo < 2.6f; tempo += Time.unscaledDeltaTime)
            {
                if (poseDormindo != null)
                {
                    float respiracao = (1f - Mathf.Cos(tempo * 2f * Mathf.PI / 1.3f)) * 0.5f;
                    jogador.transform.localScale = Vector3.Scale(escalaDormindo,
                        new Vector3(1f + respiracao * 0.008f, 1f + respiracao * 0.035f, 1f));
                    jogador.transform.position = inicio + Vector3.up * (respiracao * 0.025f);
                }
                yield return null;
            }
            jogador.transform.localScale = escalaDormindo;
            for (float tempo = 0f; tempo < 0.3f; tempo += Time.unscaledDeltaTime)
            {
                jogador.transform.position = inicio + Vector3.up * (Mathf.Sin(tempo / 0.3f * Mathf.PI) * 0.06f);
                yield return null;
            }
            RestaurarVisual();
            Vector3 destino = new Vector3(posicaoEmPe.x, posicaoEmPe.y, inicio.z);
            Vector3 passo = Vector3.Lerp(inicio, destino, 0.52f);
            for (float tempo = 0f; tempo < 0.24f; tempo += Time.unscaledDeltaTime)
            {
                jogador.transform.position = Vector3.Lerp(passo, destino, Mathf.SmoothStep(0f, 1f, tempo / 0.24f));
                yield return null;
            }
            Posicionar(posicaoEmPe);
            RestaurarFisica();
            bool terminou = false;
            // Marca antes da conversa: se a cena for trocada no meio, a abertura não se repete.
            EstadoNarrativo.Acordou = true;
            if (sistema.Iniciar("abertura", jogador.transform, () => terminou = true))
                while (!terminou) yield return null;
            EstadoNarrativo.Acordou = true;
            sistema.Sequencia = false;
            finalizada = true;
        }

        private void Posicionar(Vector2 destino)
        {
            jogador.transform.position = new Vector3(destino.x, destino.y, jogador.transform.position.z);
            if (corpo != null) { corpo.position = destino; corpo.linearVelocity = Vector2.zero; }
            Physics2D.SyncTransforms();
        }

        private void RestaurarVisual()
        {
            if (jogador == null || visual == null) return;
            visual.sprite = original;
            jogador.transform.localScale = escalaOriginal;
            if (animador != null) animador.enabled = animadorAtivo;
        }

        private void RestaurarFisica()
        {
            if (corpo != null) corpo.simulated = simulacaoOriginal;
        }

        private void OnDisable()
        {
            if (finalizada) return;
            RestaurarVisual();
            RestaurarFisica();
            if (sistema != null) sistema.Sequencia = false;
        }
    }
}
