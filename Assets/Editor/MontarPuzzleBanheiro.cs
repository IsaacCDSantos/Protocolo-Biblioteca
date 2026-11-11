using ProtocoloBiblioteca.Dialogos;
using ProtocoloBiblioteca.Puzzles;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Monta o PUZZLE 1 (calibração) na cena Banheiro. Reproduzível: se já existir um objeto
/// "PuzzleCalibracao" na cena, ele é recriado. Fora isso, só desliga (não apaga) a
/// InteracaoNarrativa do Espelho, que passa a ser o painel da BIA.
/// Coordenadas medidas sobre a arte Banheiro_Apagao.png.
/// </summary>
public static class MontarPuzzleBanheiro
{
    private const string CaminhoCena = "Assets/Scenes/Banheiro.unity";
    private static readonly Vector2 DeslocamentoPlaca = new Vector2(-0.55f, -1.35f);

    [MenuItem("Tools/Protocolo Biblioteca/Puzzles/2. Montar puzzle do banheiro", priority = 2)]
    public static void Montar()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            throw new System.InvalidOperationException("Pare o jogo antes de montar o puzzle.");
        MontarPuzzles.MontarBase();

        Scene cena = SceneManager.GetActiveScene();
        if (cena.path != CaminhoCena)
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            cena = EditorSceneManager.OpenScene(CaminhoCena);
        }

        SpriteRenderer fundo = GameObject.Find("Banheiro_Fundo").GetComponent<SpriteRenderer>();
        GameObject antigo = GameObject.Find("PuzzleCalibracao");
        if (antigo != null) Object.DestroyImmediate(antigo);

        GameObject raiz = new GameObject("PuzzleCalibracao");
        PuzzleCalibracao puzzle = raiz.AddComponent<PuzzleCalibracao>();
        puzzle.fragmento = AssetDatabase.LoadAssetAtPath<FragmentoBIA>(MontarPuzzles.CaminhoVisao);
        puzzle.painel = Ponto(raiz.transform, "PontoPainel", new Vector2(-1.4f, 0.08f));

        // ---------- 1. Placa de piso molhado: encostada na parede (pintada no fundo) ou no meio do banheiro
        ElementoCalibravel placa = Elemento(raiz.transform, "Placa", 0, 1, "Mover placa", "Mover placa");
        GameObject placaNoMeio = placa.visuaisPorEstado[1];
        // Tampas provisórias: copiam parede de cima e chão de baixo para esconder a placa pintada.
        Copia(placaNoMeio.transform, "TampaParede", fundo, new Vector2(0f, 0.806f),
            new Vector2(1.57f, 1.78f), new Vector2(1.86f, 1.70f), new Vector2(1.963f, 1.03f), new Vector2(1.432f, 1.03f))
            .cor = new Color(0.78f, 0.78f, 0.82f, 1f);
        Copia(placaNoMeio.transform, "TampaChao", fundo, new Vector2(0f, -0.32f),
            new Vector2(1.432f, 1.03f), new Vector2(1.963f, 1.03f), new Vector2(2.01f, 0.72f), new Vector2(1.68f, 0.68f), new Vector2(1.39f, 0.80f))
            .cor = new Color(0.9f, 0.9f, 0.92f, 1f);
        Vector2[] contornoPlaca =
        {
            new Vector2(1.57f, 1.78f), new Vector2(1.86f, 1.70f), new Vector2(2.01f, 0.72f), new Vector2(1.68f, 0.68f), new Vector2(1.39f, 0.80f)
        };
        for (int i = 0; i < contornoPlaca.Length; i++) contornoPlaca[i] += DeslocamentoPlaca;
        Copia(placaNoMeio.transform, "PlacaMovida", fundo, -DeslocamentoPlaca, contornoPlaca);
        placa.pontosPorEstado = new[]
        {
            Ponto(placa.transform, "Ponto_Encostada", new Vector2(1.6f, 0.45f)),
            Ponto(placa.transform, "Ponto_NoMeio", new Vector2(1.13f, -0.8f))
        };

        // ---------- 2. Cabines: a do meio aparece aberta na gravação; as outras duas são iscas
        ElementoCalibravel cabineEsq = Cabine(raiz.transform, fundo, "CabineEsquerda", new Vector2(2.43f, 0.30f), new Vector2(3.37f, 0.13f), new Vector2(2.75f, -0.15f), 0);
        ElementoCalibravel cabineMeio = Cabine(raiz.transform, fundo, "CabineMeio", new Vector2(3.58f, -0.11f), new Vector2(4.61f, -0.30f), new Vector2(4.0f, -0.72f), 1);
        ElementoCalibravel cabineDir = Cabine(raiz.transform, fundo, "CabineDireita", new Vector2(4.81f, -0.67f), new Vector2(5.83f, -0.86f), new Vector2(5.25f, -1.32f), 0);

        // ---------- 3. Torneiras: a da esquerda aparece ligada na gravação; a da direita é isca
        ElementoCalibravel torneiraEsq = Torneira(raiz.transform, fundo, "TorneiraEsquerda", Vector2.zero, new Vector2(-2.2f, -0.15f), 1);
        ElementoCalibravel torneiraDir = Torneira(raiz.transform, fundo, "TorneiraDireita", new Vector2(1.615f, 0.39f), new Vector2(-0.6f, 0.3f), 0);

        puzzle.elementos = new[] { placa, cabineEsq, cabineMeio, cabineDir, torneiraEsq, torneiraDir };

        // ---------- Chave escrita espelhada, só na imagem calibrada da CAM 02
        GameObject chaveGo = new GameObject("ChaveNoEspelho", typeof(TextMeshPro));
        chaveGo.transform.SetParent(raiz.transform, false);
        chaveGo.transform.position = new Vector3(-1.6f, 2.95f, 0f);
        chaveGo.transform.rotation = Quaternion.Euler(0f, 0f, 13f);
        chaveGo.transform.localScale = new Vector3(-1f, 1f, 1f);
        TextMeshPro texto = chaveGo.GetComponent<TextMeshPro>();
        if (TMP_Settings.defaultFontAsset != null) texto.font = TMP_Settings.defaultFontAsset;
        texto.text = puzzle.fragmento != null ? puzzle.fragmento.chave : "4R7B";
        texto.fontSize = 6f;
        texto.fontStyle = FontStyles.Bold;
        texto.alignment = TextAlignmentOptions.Center;
        texto.color = new Color(0.78f, 0.95f, 1f, 0.85f);
        texto.rectTransform.sizeDelta = new Vector2(2.5f, 0.8f);
        texto.sortingOrder = 1;
        ObjetoDeCamera naCamera = chaveGo.AddComponent<ObjetoDeCamera>();
        naCamera.aparecer = ObjetoDeCamera.Quando.SoNaCamera;
        naCamera.somenteCamera = 2;
        naCamera.liberado = false;
        puzzle.chave = naCamera;
        puzzle.textoChave = texto;

        // ---------- O Espelho deixa de abrir o diálogo antigo (componente só desligado, não apagado)
        GameObject espelho = GameObject.Find("Espelho");
        if (espelho != null)
        {
            InteracaoNarrativa antiga = espelho.GetComponent<InteracaoNarrativa>();
            if (antiga != null) antiga.enabled = false;
        }

        EditorSceneManager.MarkSceneDirty(cena);
        EditorSceneManager.SaveScene(cena);
        Debug.Log("[Puzzles] Puzzle do banheiro montado na cena Banheiro.");
    }

    // ================================================================ ajudantes

    private static ElementoCalibravel Elemento(Transform pai, string nome, int inicial, int gravado, string rotulo0, string rotulo1)
    {
        GameObject go = new GameObject(nome);
        go.transform.SetParent(pai, false);
        ElementoCalibravel e = go.AddComponent<ElementoCalibravel>();
        GameObject estado0 = new GameObject(nome + "_Estado0");
        estado0.transform.SetParent(go.transform, false);
        GameObject estado1 = new GameObject(nome + "_Estado1");
        estado1.transform.SetParent(go.transform, false);
        e.visuaisPorEstado = new[] { estado0, estado1 };
        e.rotulosPorEstado = new[] { rotulo0, rotulo1 };
        e.estadoInicial = inicial;
        e.estadoGravado = gravado;
        e.numeroCamera = 2;
        e.alcance = 0.6f;
        estado0.SetActive(inicial == 0);
        estado1.SetActive(inicial == 1);
        return e;
    }

    private static ElementoCalibravel Cabine(Transform pai, SpriteRenderer fundo, string nome, Vector2 baseEsq, Vector2 baseDir, Vector2 ponto, int gravado)
    {
        const float altura = 3.0f, porta = 0.24f;
        ElementoCalibravel e = Elemento(pai, nome, 0, gravado, "Abrir cabine", "Fechar cabine");
        Transform aberta = e.visuaisPorEstado[1].transform;
        Vector2 topoEsq = baseEsq + Vector2.up * altura, topoDir = baseDir + Vector2.up * altura;
        RecorteDoFundo interior = Cor(aberta, "Interior", fundo, new Color(0.03f, 0.03f, 0.06f), topoEsq, topoDir, baseDir, baseEsq);
        interior.coresPorVertice = new[]
        {
            new Color(0.015f, 0.015f, 0.035f), new Color(0.015f, 0.015f, 0.035f),
            new Color(0.07f, 0.075f, 0.12f), new Color(0.07f, 0.075f, 0.12f)
        };
        Cor(aberta, "PortaAberta", fundo, new Color(0.17f, 0.19f, 0.38f),
            topoEsq, topoEsq + new Vector2(porta, -0.16f), baseEsq + new Vector2(porta, 0.14f), baseEsq);
        e.pontosPorEstado = new[] { Ponto(e.transform, "Ponto", ponto) };
        return e;
    }

    private static ElementoCalibravel Torneira(Transform pai, SpriteRenderer fundo, string nome, Vector2 d, Vector2 ponto, int gravado)
    {
        ElementoCalibravel e = Elemento(pai, nome, 0, gravado, "Abrir torneira", "Fechar torneira");
        Transform ligada = e.visuaisPorEstado[1].transform;
        RecorteDoFundo agua = Cor(ligada, "Agua", fundo, new Color(0.65f, 0.88f, 1f, 0.8f),
            new Vector2(-2.19f, 1.575f) + d, new Vector2(-2.135f, 1.575f) + d, new Vector2(-2.145f, 1.32f) + d, new Vector2(-2.205f, 1.32f) + d);
        agua.coresPorVertice = new[]
        {
            new Color(0.8f, 0.95f, 1f, 0.9f), new Color(0.8f, 0.95f, 1f, 0.9f),
            new Color(0.55f, 0.8f, 1f, 0.55f), new Color(0.55f, 0.8f, 1f, 0.55f)
        };
        Cor(ligada, "Respingo", fundo, new Color(0.78f, 0.93f, 1f, 0.6f),
            new Vector2(-2.27f, 1.32f) + d, new Vector2(-2.175f, 1.35f) + d, new Vector2(-2.08f, 1.32f) + d, new Vector2(-2.175f, 1.29f) + d);
        e.pontosPorEstado = new[] { Ponto(e.transform, "Ponto", ponto) };
        e.alcance = 0.55f;
        return e;
    }

    private static Transform Ponto(Transform pai, string nome, Vector2 posicao)
    {
        GameObject go = new GameObject(nome);
        go.transform.SetParent(pai, false);
        go.transform.position = posicao;
        return go.transform;
    }

    private static RecorteDoFundo Copia(Transform pai, string nome, SpriteRenderer fundo, Vector2 deslocamento, params Vector2[] poligono)
    {
        RecorteDoFundo r = NovoRecorte(pai, nome, fundo, poligono);
        r.modo = RecorteDoFundo.Modo.CopiarFundo;
        r.deslocamentoDaCopia = deslocamento;
        r.Reconstruir();
        return r;
    }

    private static RecorteDoFundo Cor(Transform pai, string nome, SpriteRenderer fundo, Color cor, params Vector2[] poligono)
    {
        RecorteDoFundo r = NovoRecorte(pai, nome, fundo, poligono);
        r.modo = RecorteDoFundo.Modo.CorSolida;
        r.cor = cor;
        r.Reconstruir();
        return r;
    }

    private static RecorteDoFundo NovoRecorte(Transform pai, string nome, SpriteRenderer fundo, Vector2[] poligono)
    {
        GameObject go = new GameObject(nome, typeof(MeshFilter), typeof(MeshRenderer), typeof(RecorteDoFundo));
        go.transform.SetParent(pai, false);
        RecorteDoFundo r = go.GetComponent<RecorteDoFundo>();
        r.fundo = fundo;
        r.poligono = poligono;
        r.ordem = 1;
        return r;
    }
}
