using System;
using UnityEngine;

namespace ProtocoloBiblioteca.Cenario
{
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class OclusaoEstantes : MonoBehaviour
    {
        [Serializable]
        private sealed class Estante
        {
            // Coordenadas em pixels a partir do canto superior esquerdo do fundo.
            public Vector2[] silhueta;
            public Vector2 inicioDaBase;
            public Vector2 fimDaBase;

            [NonSerialized] public SpriteRenderer camada;
            [NonSerialized] public Sprite recorte;
        }

        [SerializeField] private CircleCollider2D pesDoPaulo;
        [SerializeField] private Estante[] estantes;

        private Sprite fundo;

        private void Awake()
        {
            var visual = GetComponent<SpriteRenderer>();
            fundo = visual.sprite;
            if (fundo == null || pesDoPaulo == null || estantes == null) { enabled = false; return; }

            var personagem = pesDoPaulo.GetComponent<SpriteRenderer>();
            var pivo = new Vector2(fundo.pivot.x / fundo.rect.width, fundo.pivot.y / fundo.rect.height);
            for (int i = 0; i < estantes.Length; i++)
            {
                Estante estante = estantes[i];
                if (estante.silhueta == null || estante.silhueta.Length < 3) continue;

                // Cada polígono convexo recorta os próprios pixels da estante no fundo.
                var vertices = new Vector2[estante.silhueta.Length];
                var triangulos = new ushort[(vertices.Length - 2) * 3];
                for (int v = 0; v < vertices.Length; v++)
                    vertices[v] = new Vector2(estante.silhueta[v].x, fundo.rect.height - estante.silhueta[v].y);
                for (int t = 0; t < vertices.Length - 2; t++)
                {
                    triangulos[3 * t] = 0;
                    triangulos[3 * t + 1] = (ushort)(t + 1);
                    triangulos[3 * t + 2] = (ushort)(t + 2);
                }

                Sprite recorte = Sprite.Create(fundo.texture, fundo.rect, pivo, fundo.pixelsPerUnit,
                    0, SpriteMeshType.FullRect, Vector4.zero, false);
                recorte.OverrideGeometry(vertices, triangulos);
                estante.recorte = recorte;
                var camada = new GameObject($"Frente da estante {i + 1}", typeof(SpriteRenderer));
                camada.transform.SetParent(transform, false);
                estante.camada = camada.GetComponent<SpriteRenderer>();
                estante.camada.sprite = recorte;
                estante.camada.sharedMaterial = visual.sharedMaterial;
                estante.camada.color = visual.color;
                estante.camada.sortingLayerID = personagem.sortingLayerID;
                estante.camada.sortingOrder = personagem.sortingOrder + 1;
                estante.camada.enabled = false;
            }
        }

        private void LateUpdate()
        {
            Vector2 local = transform.InverseTransformPoint(pesDoPaulo.transform.TransformPoint(pesDoPaulo.offset));
            Vector2 pixel = local * fundo.pixelsPerUnit + fundo.pivot;
            pixel.y = fundo.rect.height - pixel.y;
            foreach (Estante estante in estantes)
            {
                if (estante.camada == null) continue;
                Vector2 baseDaEstante = estante.fimDaBase - estante.inicioDaBase;
                Vector2 posicao = pixel - estante.inicioDaBase;
                estante.camada.enabled = baseDaEstante.x * posicao.y < baseDaEstante.y * posicao.x;
            }
        }

        private void OnDisable()
        {
            if (estantes == null) return;
            foreach (Estante estante in estantes)
                if (estante.camada != null) estante.camada.enabled = false;
        }

        private void OnDestroy()
        {
            if (estantes == null) return;
            foreach (Estante estante in estantes)
                if (estante.recorte != null) Destroy(estante.recorte);
        }
    }
}
