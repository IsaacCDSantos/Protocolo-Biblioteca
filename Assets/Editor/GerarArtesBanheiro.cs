using System.Collections.Generic;
using System.IO;
using ProtocoloBiblioteca.Puzzles;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Gera, por código, as artes em pixel art do puzzle do banheiro e troca os remendos provisórios:
/// - Banheiro_SemPlaca.png: pedaço do fundo com a placa apagada (preenchimento suave + textura da parede);
/// - Placa_PisoMolhado.png: a placa recortada da própria arte do fundo;
/// - Cabine_Aberta_1..3.png: interior da cabine com vaso e a porta aberta para dentro;
/// - Agua_Torneira_0..2.png: 3 quadros de água caindo.
/// Os remendos antigos (RecorteDoFundo) ficam desativados dentro dos mesmos objetos, como reserva.
/// </summary>
public static class GerarArtesBanheiro
{
    private const string Pasta = "Assets/Sprites/Puzzles";
    private const string CaminhoFundo = "Assets/Sprites/Banheiro_Apagao.png";
    private const string CaminhoCena = "Assets/Scenes/Banheiro.unity";
    private const float Ppu = 100f;
    private static readonly Vector2 PivoFundo = new Vector2(768f, 512f); // pixels do centro do fundo
    private static readonly Vector2 DeslocamentoPlaca = new Vector2(-0.55f, -1.35f);
    private static readonly Vector2[] ContornoPlaca =
    {
        new Vector2(1.57f, 1.78f), new Vector2(1.86f, 1.70f), new Vector2(2.01f, 0.72f), new Vector2(1.68f, 0.68f), new Vector2(1.39f, 0.80f)
    };

    [MenuItem("Tools/Protocolo Biblioteca/Puzzles/5. Gerar artes do banheiro (placa, cabines, água)", priority = 5)]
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
        PuzzleCalibracao puzzle = Object.FindAnyObjectByType<PuzzleCalibracao>();
        if (puzzle == null) throw new System.InvalidOperationException("Rode antes: 2. Montar puzzle do banheiro.");
        if (!AssetDatabase.IsValidFolder(Pasta)) AssetDatabase.CreateFolder("Assets/Sprites", "Puzzles");

        // Lê o PNG original direto do disco (não mexe na importação da arte do grupo).
        Texture2D fundo = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        fundo.LoadImage(File.ReadAllBytes(CaminhoFundo));

        // ---------- placa: máscara pela cor amarela dentro do contorno
        bool[,] placa = MascaraDaPlaca(fundo, out RectInt caixaPlaca);
        Vector2 origemSemPlaca;
        Texture2D semPlaca = ApagarPlaca(fundo, placa, caixaPlaca, out origemSemPlaca);
        Texture2D recortePlaca = RecortarPlaca(fundo, placa, caixaPlaca);
        Vector2 origemPlaca = PixelParaMundo(new Vector2(caixaPlaca.xMin, caixaPlaca.yMin));
        Sprite spriteSemPlaca = Salvar(semPlaca, "Banheiro_SemPlaca", SpriteAlignment.BottomLeft);
        Sprite spritePlaca = Salvar(recortePlaca, "Placa_PisoMolhado", SpriteAlignment.BottomLeft);
        Object.DestroyImmediate(fundo);

        ElementoCalibravel elPlaca = Elemento(puzzle, "Placa");
        Transform placaNoMeio = elPlaca.visuaisPorEstado[1].transform;
        DesativarRemendos(placaNoMeio);
        ColocarSprite(placaNoMeio, "Arte_FundoSemPlaca", spriteSemPlaca, origemSemPlaca);
        ColocarSprite(placaNoMeio, "Arte_Placa", spritePlaca, origemPlaca + DeslocamentoPlaca);

        // ---------- cabines
        var cabines = new (string nome, Vector2 esq, Vector2 dir)[]
        {
            ("CabineEsquerda", new Vector2(2.43f, 0.30f), new Vector2(3.37f, 0.13f)),
            ("CabineMeio", new Vector2(3.58f, -0.11f), new Vector2(4.61f, -0.30f)),
            ("CabineDireita", new Vector2(4.81f, -0.67f), new Vector2(5.83f, -0.86f))
        };
        for (int i = 0; i < cabines.Length; i++)
        {
            Texture2D t = DesenharCabine(cabines[i].esq, cabines[i].dir, out Vector2 origem);
            Sprite s = Salvar(t, "Cabine_Aberta_" + (i + 1), SpriteAlignment.BottomLeft);
            Transform aberta = Elemento(puzzle, cabines[i].nome).visuaisPorEstado[1].transform;
            DesativarRemendos(aberta);
            ColocarSprite(aberta, "Arte_CabineAberta", s, origem);
        }

        // ---------- água (3 quadros, pivô no bico da torneira)
        var quadros = new Sprite[3];
        for (int q = 0; q < 3; q++) quadros[q] = Salvar(DesenharAgua(q), "Agua_Torneira_" + q, SpriteAlignment.TopCenter);
        var torneiras = new (string nome, Vector2 bico)[]
        {
            ("TorneiraEsquerda", new Vector2(-2.163f, 1.575f)),
            ("TorneiraDireita", new Vector2(-2.163f + 1.615f, 1.575f + 0.39f))
        };
        foreach (var t in torneiras)
        {
            Transform ligada = Elemento(puzzle, t.nome).visuaisPorEstado[1].transform;
            DesativarRemendos(ligada);
            SpriteRenderer sr = ColocarSprite(ligada, "Arte_Agua", quadros[0], t.bico);
            AnimacaoQuadros anim = sr.GetComponent<AnimacaoQuadros>();
            if (anim == null) anim = sr.gameObject.AddComponent<AnimacaoQuadros>();
            anim.quadros = quadros;
            anim.quadrosPorSegundo = 10f;
        }

        EditorSceneManager.MarkSceneDirty(cena);
        EditorSceneManager.SaveScene(cena);
        Debug.Log("[Puzzles] Artes do banheiro geradas em " + Pasta + " e aplicadas na cena.");
    }

    // ================================================================ placa

    private static Vector2 MundoParaPixel(Vector2 mundo) => mundo * Ppu + PivoFundo;
    private static Vector2 PixelParaMundo(Vector2 pixel) => (pixel - PivoFundo) / Ppu;

    private static bool[,] MascaraDaPlaca(Texture2D fundo, out RectInt caixa)
    {
        Vector2[] poli = new Vector2[ContornoPlaca.Length];
        for (int i = 0; i < poli.Length; i++) poli[i] = MundoParaPixel(ContornoPlaca[i]);
        int x0 = int.MaxValue, y0 = int.MaxValue, x1 = int.MinValue, y1 = int.MinValue;
        foreach (Vector2 p in poli)
        {
            x0 = Mathf.Min(x0, Mathf.FloorToInt(p.x)); y0 = Mathf.Min(y0, Mathf.FloorToInt(p.y));
            x1 = Mathf.Max(x1, Mathf.CeilToInt(p.x)); y1 = Mathf.Max(y1, Mathf.CeilToInt(p.y));
        }
        bool[,] amarelo = new bool[fundo.width, fundo.height];
        for (int y = y0; y <= y1; y++)
            for (int x = x0; x <= x1; x++)
            {
                if (!DentroDoPoligono(new Vector2(x + 0.5f, y + 0.5f), poli)) continue;
                Color c = fundo.GetPixel(x, y);
                amarelo[x, y] = c.r > 0.3f && c.g > 0.2f && c.r - c.b > 0.15f && c.b < c.g * 0.75f;
            }
        // Dilata 2 px (contorno escuro e sombra da placa), sem sair do contorno ampliado.
        bool[,] mascara = new bool[fundo.width, fundo.height];
        int mx0 = int.MaxValue, my0 = int.MaxValue, mx1 = int.MinValue, my1 = int.MinValue;
        for (int y = y0 - 3; y <= y1 + 3; y++)
            for (int x = x0 - 3; x <= x1 + 3; x++)
            {
                bool perto = false;
                for (int dy = -2; dy <= 2 && !perto; dy++)
                    for (int dx = -2; dx <= 2 && !perto; dx++)
                    {
                        int nx = x + dx, ny = y + dy;
                        if (nx >= x0 && ny >= y0 && nx <= x1 && ny <= y1 && amarelo[nx, ny]) perto = true;
                    }
                if (!perto) continue;
                mascara[x, y] = true;
                mx0 = Mathf.Min(mx0, x); my0 = Mathf.Min(my0, y); mx1 = Mathf.Max(mx1, x); my1 = Mathf.Max(my1, y);
            }
        caixa = new RectInt(mx0, my0, mx1 - mx0 + 1, my1 - my0 + 1);
        return mascara;
    }

    /// <summary>Apaga a placa: preenchimento suave a partir da borda + textura da parede/chão de perto.</summary>
    private static Texture2D ApagarPlaca(Texture2D fundo, bool[,] mascara, RectInt caixa, out Vector2 origemMundo)
    {
        const int margem = 6;
        // A área apagada é o contorno inteiro da placa (pega também as partes escuras e a sombra).
        Vector2[] poli = new Vector2[ContornoPlaca.Length];
        for (int i = 0; i < poli.Length; i++) poli[i] = MundoParaPixel(ContornoPlaca[i]);
        int px0 = caixa.xMin, py0 = caixa.yMin, px1 = caixa.xMax, py1 = caixa.yMax;
        foreach (Vector2 p in poli)
        {
            px0 = Mathf.Min(px0, Mathf.FloorToInt(p.x)); py0 = Mathf.Min(py0, Mathf.FloorToInt(p.y));
            px1 = Mathf.Max(px1, Mathf.CeilToInt(p.x)); py1 = Mathf.Max(py1, Mathf.CeilToInt(p.y));
        }
        int ox = px0 - margem, oy = py0 - margem;
        int w = px1 - px0 + margem * 2, h = py1 - py0 + margem * 2;
        Color[,] c = new Color[w, h];
        bool[,] m = new bool[w, h];
        Color soma = Color.black; int n = 0;
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                c[x, y] = fundo.GetPixel(ox + x, oy + y);
                m[x, y] = mascara[ox + x, oy + y] || DentroDoPoligono(new Vector2(ox + x + 0.5f, oy + y + 0.5f), poli);
                if (!m[x, y]) { soma += c[x, y]; n++; }
            }
        Color media = soma / Mathf.Max(1, n);
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) if (m[x, y]) c[x, y] = media;

        // Preenchimento de Laplace: cada pixel apagado vira a média dos vizinhos (sem emenda na borda).
        for (int it = 0; it < 700; it++)
            for (int y = 1; y < h - 1; y++)
                for (int x = 1; x < w - 1; x++)
                    if (m[x, y]) c[x, y] = (c[x - 1, y] + c[x + 1, y] + c[x, y - 1] + c[x, y + 1]) * 0.25f;

        // Detalhe (rejunte dos azulejos, textura do chão) copiado de cima (parede) ou de baixo (chão).
        float divisa = MundoParaPixel(new Vector2(0f, 1.03f)).y;
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                if (!m[x, y]) continue;
                int px = ox + x, py = oy + y;
                int desloc = py >= divisa ? 81 : -32;
                Color fonte = fundo.GetPixel(px, py + desloc);
                Color borrado = Media5(fundo, px, py + desloc);
                Color r = c[x, y] + (fonte - borrado) * 0.9f;
                r.a = 1f;
                c[x, y] = r;
            }

        Texture2D t = new Texture2D(w, h, TextureFormat.RGBA32, false);
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) t.SetPixel(x, y, c[x, y]);
        t.Apply();
        origemMundo = PixelParaMundo(new Vector2(ox, oy));
        return t;
    }

    private static Texture2D RecortarPlaca(Texture2D fundo, bool[,] mascara, RectInt caixa)
    {
        Texture2D t = new Texture2D(caixa.width, caixa.height, TextureFormat.RGBA32, false);
        for (int y = 0; y < caixa.height; y++)
            for (int x = 0; x < caixa.width; x++)
            {
                Color c = fundo.GetPixel(caixa.xMin + x, caixa.yMin + y);
                // Só a placa (amarelo) e o contorno colado nela; o resto da máscara (parede) fica transparente.
                bool amarelo = c.r > 0.3f && c.g > 0.2f && c.r - c.b > 0.15f && c.b < c.g * 0.75f;
                bool contorno = !amarelo && mascara[caixa.xMin + x, caixa.yMin + y] && VizinhoAmarelo(fundo, caixa.xMin + x, caixa.yMin + y);
                c.a = amarelo || contorno ? 1f : 0f;
                t.SetPixel(x, y, c);
            }
        t.Apply();
        return t;
    }

    private static bool VizinhoAmarelo(Texture2D f, int x, int y)
    {
        for (int dy = -1; dy <= 1; dy++)
            for (int dx = -1; dx <= 1; dx++)
            {
                Color c = f.GetPixel(x + dx, y + dy);
                if (c.r > 0.3f && c.g > 0.2f && c.r - c.b > 0.15f && c.b < c.g * 0.75f) return true;
            }
        return false;
    }

    private static Color Media5(Texture2D f, int x, int y)
    {
        Color s = Color.black;
        for (int dy = -2; dy <= 2; dy++) for (int dx = -2; dx <= 2; dx++) s += f.GetPixel(x + dx, y + dy);
        return s / 25f;
    }

    private static bool DentroDoPoligono(Vector2 p, Vector2[] poli)
    {
        bool dentro = false;
        for (int i = 0, j = poli.Length - 1; i < poli.Length; j = i++)
            if ((poli[i].y > p.y) != (poli[j].y > p.y) &&
                p.x < (poli[j].x - poli[i].x) * (p.y - poli[i].y) / (poli[j].y - poli[i].y) + poli[i].x)
                dentro = !dentro;
        return dentro;
    }

    // ================================================================ cabine aberta

    private static Texture2D DesenharCabine(Vector2 baseEsq, Vector2 baseDir, out Vector2 origemMundo)
    {
        const int alturaPorta = 300;
        float minY = Mathf.Min(baseEsq.y, baseDir.y);
        int w = Mathf.RoundToInt((baseDir.x - baseEsq.x) * Ppu);
        int h = Mathf.RoundToInt((baseEsq.y - baseDir.y) * Ppu) + alturaPorta + 2;
        float inclinacao = (baseDir.y - baseEsq.y) / (baseDir.x - baseEsq.x);
        float yBaseEsq = (baseEsq.y - minY) * Ppu;
        Color vazio = new Color(0f, 0f, 0f, 0f);
        Color[] px = new Color[w * h];

        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float yb = yBaseEsq + inclinacao * x;
                float local = y - yb;
                if (local < 0f || local > alturaPorta) { px[y * w + x] = vazio; continue; }
                float v = local / alturaPorta;

                // Parede do fundo com azulejos e chão.
                Color c = Color.Lerp(new Color(0.03f, 0.035f, 0.065f), new Color(0.08f, 0.09f, 0.16f), v);
                if ((int)local % 24 == 0 || x % 18 == 0) c *= 0.65f;
                if (local < 28f) c = ((x / 9 + (int)local / 9) % 2 == 0) ? new Color(0.055f, 0.06f, 0.1f) : new Color(0.045f, 0.05f, 0.085f);

                // Vaso sanitário (caixa, tampa e base), com contorno escuro e pouca luz.
                float cx = w * 0.6f;
                float yv = yb + 18f;
                float dxv = x - cx;
                Color louca = new Color(0.36f, 0.38f, 0.45f), loucaClara = new Color(0.46f, 0.48f, 0.56f), loucaEscura = new Color(0.27f, 0.29f, 0.35f);
                Color linha = new Color(0.02f, 0.025f, 0.04f);
                if (Mathf.Abs(dxv) <= 12f && y >= yv + 34f && y <= yv + 62f)
                    c = (Mathf.Abs(dxv) >= 11.5f || y >= yv + 61f) ? linha : (y >= yv + 58f ? loucaClara : louca);
                if (Mathf.Abs(dxv) <= 6f && y >= yv && y <= yv + 18f) c = Mathf.Abs(dxv) >= 5.5f ? linha : loucaEscura;
                float ex = dxv / 17f, ey = (y - (yv + 26f)) / 11f;
                float e = ex * ex + ey * ey;
                if (e <= 1f)
                {
                    float ix = dxv / 11f, iy = (y - (yv + 27f)) / 6f;
                    if (e >= 0.85f) c = linha;
                    else if (ix * ix + iy * iy <= 1f) c = new Color(0.08f, 0.1f, 0.16f);
                    else c = y > yv + 26f ? loucaClara : louca;
                }


                // Porta aberta para dentro, presa na dobradiça da esquerda.
                const float larguraPorta = 26f;
                if (x >= 2 && x < 2 + larguraPorta)
                {
                    float t = (x - 2) / larguraPorta;
                    float topo = yb + alturaPorta - 2f - t * 18f, baixo = yb + 2f + t * 12f;
                    if (y >= baixo && y <= topo)
                    {
                        c = Color.Lerp(new Color(0.12f, 0.13f, 0.27f), new Color(0.19f, 0.21f, 0.42f), t);
                        if (x >= 1 + larguraPorta) c = new Color(0.33f, 0.37f, 0.62f);           // borda clara
                        if (x >= 20 && x <= 22 && Mathf.Abs(y - (baixo + 150f)) <= 1.5f) c = new Color(0.62f, 0.63f, 0.7f); // maçaneta
                    }
                }

                // Contorno da abertura.
                if (x <= 1 || x >= w - 2 || local <= 1.5f || local >= alturaPorta - 1.5f) c = new Color(0.01f, 0.012f, 0.025f);
                c.a = 1f;
                px[y * w + x] = c;
            }

        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        tex.SetPixels(px);
        tex.Apply();
        origemMundo = new Vector2(baseEsq.x, minY);
        return tex;
    }

    // ================================================================ água

    private static Texture2D DesenharAgua(int quadro)
    {
        const int w = 12, h = 30;
        Color[] px = new Color[w * h];
        for (int i = 0; i < px.Length; i++) px[i] = new Color(0f, 0f, 0f, 0f);
        Color nucleo = new Color(0.86f, 0.95f, 1f, 0.95f), borda = new Color(0.55f, 0.8f, 1f, 0.7f), brilho = new Color(1f, 1f, 1f, 1f);
        for (int y = 6; y < h; y++) // y = 29 é o bico; a água desce até y = 6
        {
            px[y * w + 5] = nucleo;
            px[y * w + 6] = nucleo;
            px[y * w + 4] = borda;
            px[y * w + 7] = borda;
            if ((y + quadro * 3) % 7 == 0) px[y * w + 5] = brilho;
        }
        // Respingo na pia, diferente em cada quadro.
        int[][] gotas =
        {
            new[] { 2, 4, 9, 5, 3, 2, 8, 3 },
            new[] { 1, 3, 10, 4, 3, 1, 9, 2 },
            new[] { 2, 2, 9, 3, 1, 4, 10, 5 }
        };
        int[] g = gotas[quadro];
        for (int i = 0; i < g.Length; i += 2) px[g[i + 1] * w + g[i]] = borda;
        for (int x = 3; x <= 8; x++) px[4 * w + x] = new Color(0.7f, 0.9f, 1f, 0.55f);
        Texture2D t = new Texture2D(w, h, TextureFormat.RGBA32, false);
        t.SetPixels(px);
        t.Apply();
        return t;
    }

    // ================================================================ cena e arquivos

    private static ElementoCalibravel Elemento(PuzzleCalibracao puzzle, string nome)
    {
        foreach (ElementoCalibravel e in puzzle.elementos) if (e != null && e.name == nome) return e;
        throw new System.InvalidOperationException("Elemento não encontrado: " + nome + ". Rode 2. Montar puzzle do banheiro.");
    }

    private static void DesativarRemendos(Transform visual)
    {
        foreach (RecorteDoFundo r in visual.GetComponentsInChildren<RecorteDoFundo>(true)) r.gameObject.SetActive(false);
    }

    private static SpriteRenderer ColocarSprite(Transform pai, string nome, Sprite sprite, Vector2 posicao)
    {
        Transform t = pai.Find(nome);
        if (t == null)
        {
            t = new GameObject(nome, typeof(SpriteRenderer)).transform;
            t.SetParent(pai, false);
        }
        t.position = new Vector3(posicao.x, posicao.y, 0f);
        SpriteRenderer sr = t.GetComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = 1;
        return sr;
    }

    private static Sprite Salvar(Texture2D textura, string nome, SpriteAlignment alinhamento)
    {
        string caminho = Pasta + "/" + nome + ".png";
        File.WriteAllBytes(caminho, textura.EncodeToPNG());
        Object.DestroyImmediate(textura);
        AssetDatabase.ImportAsset(caminho, ImportAssetOptions.ForceUpdate);
        TextureImporter imp = (TextureImporter)AssetImporter.GetAtPath(caminho);
        imp.textureType = TextureImporterType.Sprite;
        imp.spriteImportMode = SpriteImportMode.Single;
        imp.spritePixelsPerUnit = Ppu;
        imp.filterMode = FilterMode.Point;
        imp.textureCompression = TextureImporterCompression.Uncompressed;
        imp.mipmapEnabled = false;
        imp.alphaIsTransparency = true;
        TextureImporterSettings ajustes = new TextureImporterSettings();
        imp.ReadTextureSettings(ajustes);
        ajustes.spriteAlignment = (int)alinhamento;
        imp.SetTextureSettings(ajustes);
        imp.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(caminho);
    }
}
