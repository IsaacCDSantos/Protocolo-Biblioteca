using UnityEngine;

namespace ProtocoloBiblioteca.Puzzles
{
    /// <summary>
    /// Desenha um polígono por cima do fundo da cena. Serve como arte provisória:
    /// - CopiarFundo: copia um pedaço do próprio fundo de outro lugar (tampar um objeto pintado,
    ///   ou "mover" um objeto pintado para outra posição);
    /// - CorSolida: preenche com uma cor (ou degradê por vértice), ex.: interior de cabine, água.
    /// O polígono deve ser convexo e fica em coordenadas locais deste objeto.
    /// Quando o grupo tiver a arte final, basta trocar este objeto por um SpriteRenderer.
    /// </summary>
    [ExecuteAlways]
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public class RecorteDoFundo : MonoBehaviour
    {
        public enum Modo { CopiarFundo, CorSolida }

        public Modo modo = Modo.CopiarFundo;
        [Tooltip("Fundo da sala (SpriteRenderer). Também fornece o material.")]
        public SpriteRenderer fundo;
        [Tooltip("Pontos do polígono convexo, em coordenadas locais deste objeto.")]
        public Vector2[] poligono;
        [Tooltip("CopiarFundo: de onde copiar, em unidades do mundo, em relação ao lugar onde é desenhado.")]
        public Vector2 deslocamentoDaCopia;
        public Color cor = Color.white;
        [Tooltip("Opcional: uma cor por ponto do polígono, para degradês.")]
        public Color[] coresPorVertice;
        public int ordem = 1;

        private Mesh malha;
        private Texture2D gradiente;
        private bool sujo = true;

        private void OnEnable() { sujo = true; Reconstruir(); }
        private void OnValidate() { sujo = true; }

        private void Update() { if (sujo) Reconstruir(); }

        private void OnDestroy()
        {
            Apagar(malha);
            Apagar(gradiente);
        }

        private static void Apagar(Object objeto)
        {
            if (objeto == null) return;
            if (Application.isPlaying) Destroy(objeto); else DestroyImmediate(objeto);
        }

        public void Reconstruir()
        {
            sujo = false;
            MeshRenderer render = GetComponent<MeshRenderer>();
            if (fundo == null || fundo.sprite == null || poligono == null || poligono.Length < 3)
            {
                render.enabled = false;
                return;
            }

            if (malha == null) malha = new Mesh { name = "Recorte " + name, hideFlags = HideFlags.DontSave };
            Sprite sprite = fundo.sprite;
            Texture2D textura = sprite.texture;
            Rect area = sprite.textureRect;
            int n = poligono.Length;
            float minY = float.MaxValue, maxY = float.MinValue;
            foreach (Vector2 p in poligono) { minY = Mathf.Min(minY, p.y); maxY = Mathf.Max(maxY, p.y); }
            float altura = Mathf.Max(0.0001f, maxY - minY);

            var vertices = new Vector3[n];
            var uvs = new Vector2[n];
            for (int i = 0; i < n; i++)
            {
                vertices[i] = poligono[i];
                if (modo == Modo.CopiarFundo)
                {
                    Vector3 mundo = transform.TransformPoint(poligono[i]) + (Vector3)deslocamentoDaCopia;
                    Vector2 local = fundo.transform.InverseTransformPoint(mundo);
                    Vector2 pixel = local * sprite.pixelsPerUnit + sprite.pivot;
                    uvs[i] = new Vector2((area.x + pixel.x) / textura.width, (area.y + pixel.y) / textura.height);
                }
                else uvs[i] = new Vector2(0.5f, (poligono[i].y - minY) / altura); // posição no degradê
            }
            var triangulos = new int[(n - 2) * 3];
            for (int t = 0; t < n - 2; t++)
            {
                triangulos[3 * t] = 0;
                triangulos[3 * t + 1] = t + 1;
                triangulos[3 * t + 2] = t + 2;
            }

            malha.Clear();
            malha.vertices = vertices;
            malha.uv = uvs;
            malha.triangles = triangulos;
            malha.RecalculateBounds();
            GetComponent<MeshFilter>().sharedMesh = malha;

            // O shader de sprite do URP ignora cor de vértice em MeshRenderer:
            // a cor vai numa textura pequena (degradê de baixo para cima).
            Texture texturaUsada = textura;
            if (modo == Modo.CorSolida)
            {
                if (gradiente == null)
                    gradiente = new Texture2D(1, 16, TextureFormat.RGBA32, false)
                    { hideFlags = HideFlags.DontSave, wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
                Color baixo = MediaDasCores(minY, altura, false), cima = MediaDasCores(minY, altura, true);
                var pixels = new Color[16];
                for (int y = 0; y < 16; y++) pixels[y] = Color.Lerp(baixo, cima, y / 15f);
                gradiente.SetPixels(pixels);
                gradiente.Apply();
                texturaUsada = gradiente;
            }

            render.sharedMaterial = fundo.sharedMaterial;
            var bloco = new MaterialPropertyBlock();
            bloco.SetTexture("_MainTex", texturaUsada);
            bloco.SetColor("_Color", modo == Modo.CopiarFundo ? fundo.color * cor : Color.white); // na cópia, 'cor' escurece/clareia
            render.SetPropertyBlock(bloco);
            render.sortingLayerID = fundo.sortingLayerID;
            render.sortingOrder = ordem;
            render.enabled = true;
        }

        /// <summary>Média das cores por vértice da metade de cima ou de baixo do polígono.</summary>
        private Color MediaDasCores(float minY, float altura, bool metadeDeCima)
        {
            if (coresPorVertice == null || coresPorVertice.Length == 0) return cor;
            Color soma = Color.clear;
            int contagem = 0;
            for (int i = 0; i < poligono.Length && i < coresPorVertice.Length; i++)
            {
                bool emCima = (poligono[i].y - minY) / altura >= 0.5f;
                if (emCima != metadeDeCima) continue;
                soma += coresPorVertice[i];
                contagem++;
            }
            return contagem > 0 ? soma / contagem : cor;
        }
    }
}
