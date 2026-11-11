using System.Collections.Generic;
using System.IO;
using ProtocoloBiblioteca.Puzzles;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Gera, por código, as artes em pixel art do puzzle do catálogo:
/// - Catalogo_Monitor.png: moldura de monitor CRT para a tela do catálogo;
/// - Consulta_TintaInvisivel.png: anotação escrita à mão brilhando (tinta UV), a partir dos registros.
/// Rode de novo pelo menu se mudar os registros do catálogo, para a anotação acompanhar.
/// </summary>
public static class GerarArtesCatalogo
{
    private const string Pasta = "Assets/Sprites/Puzzles";
    public const string CaminhoMonitor = Pasta + "/Catalogo_Monitor.png";
    public const string CaminhoAnotacao = Pasta + "/Consulta_TintaInvisivel.png";
    private const string CaminhoCena = "Assets/Scenes/SalaConsulta.unity";

    // Área da tela dentro do monitor (em pixels da textura; escala 4x na UI).
    private const int Largura = 280, Altura = 160;
    private const int TelaEsq = 14, TelaDir = Largura - 15, TelaBaixo = 22, TelaCima = Altura - 15;

    [MenuItem("Tools/Protocolo Biblioteca/Puzzles/4. Gerar artes do catálogo (monitor e anotação)", priority = 4)]
    public static void Gerar()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            throw new System.InvalidOperationException("Pare o jogo antes de gerar as artes.");

        Scene cena = SceneManager.GetActiveScene();
        if (cena.path != CaminhoCena)
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            cena = EditorSceneManager.OpenScene(CaminhoCena);
        }
        PuzzleCatalogo puzzle = Object.FindAnyObjectByType<PuzzleCatalogo>();
        if (puzzle == null) throw new System.InvalidOperationException("Rode antes: 3. Montar puzzle do catálogo.");

        if (!AssetDatabase.IsValidFolder(Pasta)) AssetDatabase.CreateFolder("Assets/Sprites", "Puzzles");
        Salvar(DesenharMonitor(), CaminhoMonitor, 100f);
        Salvar(DesenharAnotacao(puzzle.MontarAnotacao()), CaminhoAnotacao, 30f);

        // Monitor: a tela do catálogo passa a usar a moldura.
        puzzle.molduraMonitor = AssetDatabase.LoadAssetAtPath<Sprite>(CaminhoMonitor);
        puzzle.tamanhoMonitor = new Vector2(Largura * 4f, Altura * 4f);
        puzzle.margemTela = new Vector4(TelaEsq * 4f + 4f, TelaBaixo * 4f + 4f, (Largura - TelaDir) * 4f + 4f, (Altura - TelaCima) * 4f + 4f);

        // Anotação: sprite no lugar do texto roxo (o texto fica guardado, desativado, como reserva).
        Transform nota = puzzle.anotacao != null ? puzzle.anotacao.transform : null;
        Transform arte = puzzle.transform.Find("AnotacaoArte");
        if (arte == null)
        {
            arte = new GameObject("AnotacaoArte", typeof(SpriteRenderer)).transform;
            arte.SetParent(puzzle.transform, false);
            ObjetoDeCamera naCamera = arte.gameObject.AddComponent<ObjetoDeCamera>();
            naCamera.aparecer = ObjetoDeCamera.Quando.SoNaCamera;
            naCamera.somenteCamera = puzzle.numeroCamera;
        }
        if (nota != null)
        {
            arte.position = nota.position;
            arte.rotation = nota.rotation;
            nota.gameObject.SetActive(false);
        }
        SpriteRenderer sr = arte.GetComponent<SpriteRenderer>();
        sr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(CaminhoAnotacao);
        sr.sortingOrder = 1;

        EditorUtility.SetDirty(puzzle);
        EditorSceneManager.MarkSceneDirty(cena);
        EditorSceneManager.SaveScene(cena);
        Debug.Log("[Puzzles] Artes do catálogo geradas em " + Pasta + ".");
    }

    // ================================================================ monitor

    private static Texture2D DesenharMonitor()
    {
        Color vazio = new Color(0f, 0f, 0f, 0f);
        Color corpo = new Color(0.23f, 0.25f, 0.31f), contorno = new Color(0.06f, 0.07f, 0.1f);
        Color luz = new Color(0.37f, 0.4f, 0.48f), sombra = new Color(0.15f, 0.16f, 0.21f);
        Color[] px = new Color[Largura * Altura];
        for (int i = 0; i < px.Length; i++) px[i] = vazio;

        // Corpo arredondado, com contorno, luz em cima/esquerda e sombra embaixo/direita.
        for (int y = 0; y < Altura; y++)
            for (int x = 0; x < Largura; x++)
            {
                if (!Arredondado(x, y, 0, 0, Largura, Altura, 7)) continue;
                bool borda = !Arredondado(x - 1, y, 0, 0, Largura, Altura, 7) || !Arredondado(x + 1, y, 0, 0, Largura, Altura, 7) ||
                             !Arredondado(x, y - 1, 0, 0, Largura, Altura, 7) || !Arredondado(x, y + 1, 0, 0, Largura, Altura, 7);
                Color c = corpo;
                if (borda) c = contorno;
                else if (!Arredondado(x - 2, y, 0, 0, Largura, Altura, 7) || !Arredondado(x, y + 2, 0, 0, Largura, Altura, 7)) c = luz;
                else if (!Arredondado(x + 2, y, 0, 0, Largura, Altura, 7) || !Arredondado(x, y - 2, 0, 0, Largura, Altura, 7)) c = sombra;
                px[y * Largura + x] = c;
            }

        // Rebaixo da tela (bisel escuro em cima/esquerda, claro embaixo/direita).
        int rEsq = TelaEsq - 3, rDir = TelaDir + 3, rBaixo = TelaBaixo - 3, rCima = TelaCima + 3;
        for (int y = rBaixo; y <= rCima; y++)
            for (int x = rEsq; x <= rDir; x++)
            {
                Color c = new Color(0.05f, 0.06f, 0.08f);
                if (y == rCima || x == rEsq) c = new Color(0.03f, 0.035f, 0.05f);
                else if (y == rBaixo || x == rDir) c = new Color(0.32f, 0.35f, 0.42f);
                px[y * Largura + x] = c;
            }

        // Vidro da tela: azul-escuro, vinheta, linhas de varredura e um reflexo diagonal.
        float cx = (TelaEsq + TelaDir) * 0.5f, cy = (TelaBaixo + TelaCima) * 0.5f;
        float rx = (TelaDir - TelaEsq) * 0.5f, ry = (TelaCima - TelaBaixo) * 0.5f;
        for (int y = TelaBaixo; y <= TelaCima; y++)
            for (int x = TelaEsq; x <= TelaDir; x++)
            {
                float dx = (x - cx) / rx, dy = (y - cy) / ry;
                float vinheta = Mathf.Clamp01(1f - 0.45f * (dx * dx + dy * dy));
                Color c = new Color(0.035f, 0.065f, 0.12f) * (0.55f + 0.45f * vinheta);
                if (y % 2 == 0) c *= 0.82f;
                float faixa = (x - TelaEsq) + (TelaCima - y) * 0.9f;
                if (faixa > 18f && faixa < 30f && x < cx) c += new Color(0.025f, 0.03f, 0.04f);
                c.a = 1f;
                px[y * Largura + x] = c;
            }

        // Base: grade de ventilação, plaquinha central, botão e LED de energia.
        for (int i = 0; i < 7; i++)
            for (int y = 7; y <= 13; y++) px[y * Largura + (18 + i * 4)] = contorno;
        for (int y = 8; y <= 13; y++)
            for (int x = Largura / 2 - 20; x <= Largura / 2 + 20; x++)
                px[y * Largura + x] = (y == 13 || x == Largura / 2 - 20) ? sombra : new Color(0.29f, 0.32f, 0.39f);
        foreach (int x in new[] { Largura / 2 - 8, Largura / 2, Largura / 2 + 8 }) px[10 * Largura + x] = new Color(0.55f, 0.75f, 1f);
        for (int y = 8; y <= 12; y++)
            for (int x = Largura - 44; x <= Largura - 40; x++) px[y * Largura + x] = (y == 12 || x == Largura - 44) ? sombra : luz;
        for (int y = 9; y <= 10; y++)
            for (int x = Largura - 28; x <= Largura - 24; x++) px[y * Largura + x] = new Color(0.35f, 1f, 0.55f);
        px[11 * Largura + (Largura - 26)] = new Color(0.2f, 0.55f, 0.32f);

        Texture2D t = new Texture2D(Largura, Altura, TextureFormat.RGBA32, false);
        t.SetPixels(px);
        t.Apply();
        return t;
    }

    private static bool Arredondado(int x, int y, int x0, int y0, int w, int h, int r)
    {
        if (x < x0 || y < y0 || x >= x0 + w || y >= y0 + h) return false;
        int cx = Mathf.Clamp(x, x0 + r, x0 + w - 1 - r), cy = Mathf.Clamp(y, y0 + r, y0 + h - 1 - r);
        int dx = x - cx, dy = y - cy;
        return dx * dx + dy * dy <= r * r;
    }

    // ================================================================ anotação

    private static Texture2D DesenharAnotacao(string texto)
    {
        TMP_FontAsset fonte = TMP_Settings.defaultFontAsset;
        fonte.TryAddCharacters(texto.Replace("\n", ""));
        Texture2D atlas = CopiaLegivel(fonte.atlasTexture);

        const float alturaLinha = 18f;
        const int margem = 6;
        const float inclinacao = 0.28f; // letra puxada para a direita, como escrita à mão
        float s = alturaLinha / fonte.faceInfo.lineHeight;
        string[] linhas = texto.Split('\n');

        float larguraMax = 0f;
        foreach (string linha in linhas)
        {
            float w = 0f;
            foreach (char c in linha)
                if (fonte.characterLookupTable.TryGetValue(c, out TMP_Character ch)) w += ch.glyph.metrics.horizontalAdvance * s;
            larguraMax = Mathf.Max(larguraMax, w);
        }
        int largura = Mathf.CeilToInt(larguraMax + alturaLinha * inclinacao) + margem * 2 + 6;
        int altura = Mathf.CeilToInt(linhas.Length * alturaLinha) + margem * 2;
        bool[,] tinta = new bool[largura, altura];

        System.Random acaso = new System.Random(7);
        for (int l = 0; l < linhas.Length; l++)
        {
            float linhaBase = altura - margem - (l + 1) * alturaLinha - fonte.faceInfo.descentLine * s;
            float caneta = margem + (l == 0 ? 0 : 3) + acaso.Next(0, 3);
            foreach (char c in linhas[l])
            {
                if (!fonte.characterLookupTable.TryGetValue(c, out TMP_Character ch)) continue;
                var g = ch.glyph;
                int tremida = acaso.Next(0, 5) == 0 ? (acaso.Next(0, 2) == 0 ? -1 : 1) : 0;
                float x0 = caneta + g.metrics.horizontalBearingX * s;
                float y0 = linhaBase + (g.metrics.horizontalBearingY - g.metrics.height) * s + tremida;
                int w = Mathf.CeilToInt(g.metrics.width * s), h = Mathf.CeilToInt(g.metrics.height * s);
                for (int dy = 0; dy < h; dy++)
                    for (int dx = 0; dx < w; dx++)
                    {
                        float u = (g.glyphRect.x + (dx + 0.5f) / s) / atlas.width;
                        float v = (g.glyphRect.y + (dy + 0.5f) / s) / atlas.height;
                        if (atlas.GetPixelBilinear(u, v).a < 0.5f) continue;
                        float altura0 = y0 + dy - linhaBase;
                        int x = Mathf.RoundToInt(x0 + dx + altura0 * inclinacao);
                        int y = Mathf.RoundToInt(y0 + dy);
                        if (x < 0 || y < 0 || x >= largura - 1 || y >= altura) continue;
                        tinta[x, y] = true;
                        tinta[x + 1, y] = true; // traço mais grosso, de caneta
                    }
                caneta += g.metrics.horizontalAdvance * s;
            }
        }
        Object.DestroyImmediate(atlas);

        // Brilho em degraus (pixel art): núcleo claro e halo roxo que vai sumindo.
        Color[] niveis =
        {
            new Color(0.97f, 0.9f, 1f, 1f), new Color(0.8f, 0.52f, 1f, 0.8f),
            new Color(0.62f, 0.36f, 1f, 0.42f), new Color(0.5f, 0.25f, 0.95f, 0.16f)
        };
        Color[] px = new Color[largura * altura];
        for (int y = 0; y < altura; y++)
            for (int x = 0; x < largura; x++)
            {
                int d = Distancia(tinta, x, y, largura, altura, 2);
                px[y * largura + x] = d <= 2 ? niveis[d] : new Color(0f, 0f, 0f, 0f);
            }
        Texture2D t = new Texture2D(largura, altura, TextureFormat.RGBA32, false);
        t.SetPixels(px);
        t.Apply();
        return t;
    }

    private static int Distancia(bool[,] tinta, int x, int y, int w, int h, int raio)
    {
        int melhor = int.MaxValue;
        for (int dy = -raio; dy <= raio; dy++)
            for (int dx = -raio; dx <= raio; dx++)
            {
                int nx = x + dx, ny = y + dy;
                if (nx < 0 || ny < 0 || nx >= w || ny >= h || !tinta[nx, ny]) continue;
                int d = Mathf.Max(Mathf.Abs(dx), Mathf.Abs(dy));
                if (d < melhor) melhor = d;
            }
        return melhor;
    }

    private static Texture2D CopiaLegivel(Texture origem)
    {
        RenderTexture rt = RenderTexture.GetTemporary(origem.width, origem.height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear);
        Graphics.Blit(origem, rt);
        RenderTexture anterior = RenderTexture.active;
        RenderTexture.active = rt;
        Texture2D copia = new Texture2D(origem.width, origem.height, TextureFormat.RGBA32, false, true);
        copia.ReadPixels(new Rect(0, 0, origem.width, origem.height), 0, 0);
        copia.Apply();
        RenderTexture.active = anterior;
        RenderTexture.ReleaseTemporary(rt);
        return copia;
    }

    // ================================================================ salvar

    private static void Salvar(Texture2D textura, string caminho, float pixelsPorUnidade)
    {
        File.WriteAllBytes(caminho, textura.EncodeToPNG());
        Object.DestroyImmediate(textura);
        AssetDatabase.ImportAsset(caminho, ImportAssetOptions.ForceUpdate);
        TextureImporter imp = (TextureImporter)AssetImporter.GetAtPath(caminho);
        imp.textureType = TextureImporterType.Sprite;
        imp.spriteImportMode = SpriteImportMode.Single;
        imp.spritePixelsPerUnit = pixelsPorUnidade;
        imp.filterMode = FilterMode.Point;
        imp.textureCompression = TextureImporterCompression.Uncompressed;
        imp.mipmapEnabled = false;
        imp.alphaIsTransparency = true;
        imp.SaveAndReimport();
    }
}
