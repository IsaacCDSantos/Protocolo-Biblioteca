using System;
using UnityEngine;

namespace ProtocoloBiblioteca.Cenario
{
    /// <summary>
    /// Esconde o Paulo quando ele fica logo atrás de uma estante mais alta que ele.
    /// Na arte, o sprite do Paulo é um pouco mais alto que as estantes; sem isto, a cabeça dele
    /// "vaza" por cima da estante. Complementa o OclusaoEstantes, que cobre só os pixels da própria estante.
    /// Cada zona é a linha da parte de trás da estante (pixels do fundo, origem no canto superior esquerdo):
    /// - até "escondidoAte" pixels atrás da linha, o Paulo some por completo;
    /// - entre "escondidoAte" e "visivelApos", ele reaparece aos poucos;
    /// - perto das pontas da estante ("margemLateral"), o efeito diminui, para não sumir quem está ao lado dela.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class EsconderAtrasDeEstantes : MonoBehaviour
    {
        [Serializable]
        private sealed class Zona
        {
            [Tooltip("Linha da parte de trás da estante, da esquerda para a direita (pixels do fundo).")]
            public Vector2[] traseira;
            [Min(0f)] public float escondidoAte = 40f;
            [Min(1f)] public float visivelApos = 100f;
            [Min(1f)] public float margemLateral = 40f;
        }

        [SerializeField] private CircleCollider2D pesDoPaulo;
        [SerializeField] private Zona[] zonas;
        [SerializeField, Min(0.1f)] private float velocidadeDoFade = 6f;

        private Sprite fundo;
        private SpriteRenderer paulo;
        private float alfa = 1f;

        private void Awake()
        {
            fundo = GetComponent<SpriteRenderer>().sprite;
            paulo = pesDoPaulo != null ? pesDoPaulo.GetComponent<SpriteRenderer>() : null;
            if (fundo == null || paulo == null || zonas == null) enabled = false;
        }

        private void LateUpdate()
        {
            Vector2 local = transform.InverseTransformPoint(pesDoPaulo.transform.TransformPoint(pesDoPaulo.offset));
            Vector2 pixel = local * fundo.pixelsPerUnit + fundo.pivot;
            pixel.y = fundo.rect.height - pixel.y;

            float alvo = 1f;
            foreach (Zona zona in zonas) alvo = Mathf.Min(alvo, AlfaNaZona(zona, pixel));
            alfa = Mathf.MoveTowards(alfa, alvo, velocidadeDoFade * Time.deltaTime);
            Aplicar(alfa);
        }

        private void OnDisable()
        {
            alfa = 1f;
            if (paulo != null) Aplicar(1f);
        }

        private void Aplicar(float valor)
        {
            Color cor = paulo.color;
            if (Mathf.Approximately(cor.a, valor)) return;
            cor.a = valor;
            paulo.color = cor;
        }

        private static float AlfaNaZona(Zona zona, Vector2 pes)
        {
            Vector2[] linha = zona.traseira;
            if (linha == null || linha.Length < 2) return 1f;
            float inicio = linha[0].x, fim = linha[linha.Length - 1].x;
            if (pes.x <= inicio || pes.x >= fim) return 1f;

            // Altura da linha de trás no x dos pés (a linha pode ter várias partes).
            float yLinha = linha[linha.Length - 1].y;
            for (int i = 0; i < linha.Length - 1; i++)
            {
                if (pes.x > linha[i + 1].x) continue;
                float t = Mathf.InverseLerp(linha[i].x, linha[i + 1].x, pes.x);
                yLinha = Mathf.Lerp(linha[i].y, linha[i + 1].y, t);
                break;
            }

            float atras = yLinha - pes.y; // positivo: pés acima da linha, ou seja, atrás da estante
            if (atras <= 0f) return 1f;
            float lateral = Mathf.Clamp01(Mathf.Min(pes.x - inicio, fim - pes.x) / zona.margemLateral);
            float profundidade = 1f - Mathf.Clamp01((atras - zona.escondidoAte) / Mathf.Max(1f, zona.visivelApos - zona.escondidoAte));
            return 1f - lateral * profundidade;
        }
    }
}
