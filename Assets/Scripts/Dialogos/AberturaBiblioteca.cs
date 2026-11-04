using System.Collections;
using UnityEngine;

namespace ProtocoloBiblioteca.Dialogos
{
    [DefaultExecutionOrder(-90)]
    public class AberturaBiblioteca : MonoBehaviour
    {
        public Sprite poseDormindo;
        public Vector2 posicaoSentado = new Vector2(9.05f, 0.65f);
        public Vector2 posicaoEmPe = new Vector2(8.4f, -0.2f);
        private SistemaDialogo sistema;
        private Movimento jogador;
        private SpriteRenderer visual;
        private Animator animador;
        private Sprite original;
        private Vector3 escalaOriginal;
        private bool animadorAtivo, finalizada;

        private void Awake()
        {
            sistema = GetComponent<SistemaDialogo>();
            if (!EstadoNarrativo.Acordou) sistema.Sequencia = true;
        }

        private IEnumerator Start()
        {
            if (EstadoNarrativo.Acordou) yield break;
            jogador = FindFirstObjectByType<Movimento>();
            if (jogador == null) { sistema.Sequencia = false; yield break; }
            visual = jogador.GetComponent<SpriteRenderer>();
            animador = jogador.GetComponent<Animator>();
            original = visual.sprite;
            escalaOriginal = jogador.transform.localScale;
            animadorAtivo = animador != null && animador.enabled;
            if (animador != null) animador.enabled = false;
            if (poseDormindo != null)
            {
                visual.sprite = poseDormindo;
                // A pose mantém a mesma escala física aproximada do personagem original.
                float altura = original.bounds.size.y * escalaOriginal.y * 0.78f;
                Vector2[] vertices = poseDormindo.vertices;
                float minimo = float.MaxValue, maximo = float.MinValue;
                foreach (Vector2 vertice in vertices) { minimo = Mathf.Min(minimo, vertice.y); maximo = Mathf.Max(maximo, vertice.y); }
                float fator = altura / Mathf.Max(0.01f, maximo - minimo);
                jogador.transform.localScale = new Vector3(fator, fator, 1f);
            }
            Posicionar(posicaoSentado);
            yield return new WaitForSecondsRealtime(2f);
            // Pequeno despertar; a pose dedicada pode ser substituída por animação no Inspector.
            Vector3 inicio = jogador.transform.position;
            for (float tempo = 0f; tempo < 0.3f; tempo += Time.unscaledDeltaTime)
            {
                jogador.transform.position = inicio + Vector3.up * (Mathf.Sin(tempo / 0.3f * Mathf.PI) * 0.06f);
                yield return null;
            }
            RestaurarVisual();
            Posicionar(posicaoEmPe);
            bool terminou = false;
            if (sistema.Iniciar("abertura", jogador.transform, () => terminou = true))
                while (!terminou) yield return null;
            EstadoNarrativo.Acordou = true;
            sistema.Sequencia = false;
            finalizada = true;
        }

        private void Posicionar(Vector2 destino)
        {
            jogador.transform.position = new Vector3(destino.x, destino.y, jogador.transform.position.z);
            Rigidbody2D rb = jogador.GetComponent<Rigidbody2D>();
            if (rb != null) { rb.position = destino; rb.linearVelocity = Vector2.zero; }
            Physics2D.SyncTransforms();
        }

        private void RestaurarVisual()
        {
            if (jogador == null || visual == null) return;
            visual.sprite = original;
            jogador.transform.localScale = escalaOriginal;
            if (animador != null) animador.enabled = animadorAtivo;
        }

        private void OnDisable()
        {
            if (finalizada) return;
            RestaurarVisual();
            if (sistema != null) sistema.Sequencia = false;
        }
    }
}
