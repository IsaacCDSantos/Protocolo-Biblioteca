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

            [NonSerialized] public Renderer camada;
            [NonSerialized] public Mesh recorte;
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
            Texture2D textura = fundo.texture;
            Rect area = fundo.textureRect;
            var bloco = new MaterialPropertyBlock();
            bloco.SetTexture("_MainTex", textura);
            for (int i = 0; i < estantes.Length; i++)
            {
                Estante estante = estantes[i];
                if (estante.silhueta == null || estante.silhueta.Length < 3) continue;

                // Cada polígono convexo recorta os próprios pixels da estante no fundo.
                // (Sprite.OverrideGeometry é recusado nesta versão do Unity, então o recorte é uma malha própria.)
                int n = estante.silhueta.Length;
                var vertices = new Vector3[n];
                var uvs = new Vector2[n];
                var cores = new Color[n];
                var triangulos = new int[(n - 2) * 3];
                for (int v = 0; v < n; v++)
                {
                    var ponto = new Vector2(estante.silhueta[v].x, fundo.rect.height - estante.silhueta[v].y);
                    vertices[v] = (ponto - fundo.pivot) / fundo.pixelsPerUnit;
                    uvs[v] = new Vector2((area.x + ponto.x) / textura.width, (area.y + ponto.y) / textura.height);
                    cores[v] = Color.white;
                }
                for (int t = 0; t < n - 2; t++)
                {
                    triangulos[3 * t] = 0;
                    triangulos[3 * t + 1] = t + 1;
                    triangulos[3 * t + 2] = t + 2;
                }

                var recorte = new Mesh { name = $"Recorte da estante {i + 1}" };
                recorte.vertices = vertices;
                recorte.uv = uvs;
                recorte.colors = cores;
                recorte.triangles = triangulos;
                recorte.RecalculateBounds();
                estante.recorte = recorte;

                var camada = new GameObject($"Frente da estante {i + 1}", typeof(MeshFilter), typeof(MeshRenderer));
                camada.transform.SetParent(transform, false);
                camada.GetComponent<MeshFilter>().sharedMesh = recorte;
                var malha = camada.GetComponent<MeshRenderer>();
                malha.sharedMaterial = visual.sharedMaterial;
                malha.SetPropertyBlock(bloco);
                malha.sortingLayerID = personagem.sortingLayerID;
                malha.sortingOrder = personagem.sortingOrder + 1;
                malha.enabled = false;
                estante.camada = malha;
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
