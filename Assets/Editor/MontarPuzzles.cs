using ProtocoloBiblioteca.Puzzles;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Monta, de forma reproduzível, a base dos puzzles: prefabs do Terminal da BIA e do overlay de câmera
/// (em Assets/Resources/Puzzles) e as fichas dos fragmentos (em Assets/Dados/Puzzles).
/// Não apaga nada que já exista: só cria o que estiver faltando.
/// </summary>
public static class MontarPuzzles
{
    private const string Menu = "Tools/Protocolo Biblioteca/Puzzles/";
    private const string PastaPrefabs = "Assets/Resources/Puzzles";
    private const string PastaDados = "Assets/Dados/Puzzles";
    public const string CaminhoTerminal = PastaPrefabs + "/TerminalBIA.prefab";
    public const string CaminhoOverlay = PastaPrefabs + "/OverlayCamera.prefab";
    public const string CaminhoVisao = PastaDados + "/Fragmento_Visao.asset";
    public const string CaminhoIndice = PastaDados + "/Fragmento_Indice.asset";

    // ================================================================ menus

    [MenuItem(Menu + "1. Montar base (prefabs e fragmentos)", priority = 1)]
    public static void MontarBase() { Montar(false); }

    [MenuItem(Menu + "Recriar prefabs (desfaz ajustes feitos nos prefabs)", priority = 60)]
    public static void RecriarPrefabs() { Montar(true); }

    [MenuItem(Menu + "Testar no Play/Terminal - visão", priority = 100)]
    private static void TestarTerminalVisao() { TerminalBIA.Abrir(AssetDatabase.LoadAssetAtPath<FragmentoBIA>(CaminhoVisao)); }

    [MenuItem(Menu + "Testar no Play/Terminal - índice", priority = 101)]
    private static void TestarTerminalIndice() { TerminalBIA.Abrir(AssetDatabase.LoadAssetAtPath<FragmentoBIA>(CaminhoIndice)); }

    [MenuItem(Menu + "Testar no Play/CAM 02 com chiado forte", priority = 120)]
    private static void TestarCam02() { ModoCamera.Abrir(2, 0.85f); ModoCamera.DefinirLegenda("Calibração 0/3"); }

    [MenuItem(Menu + "Testar no Play/CAM 03 limpa", priority = 121)]
    private static void TestarCam03() { ModoCamera.Abrir(3, 0f); }

    [MenuItem(Menu + "Testar no Play/Diminuir chiado (0.3)", priority = 122)]
    private static void TestarChiado() { ModoCamera.DefinirChiado(0.3f); ModoCamera.DefinirLegenda("Calibração 2/3"); }

    [MenuItem(Menu + "Testar no Play/Terminal - visão", true)]
    [MenuItem(Menu + "Testar no Play/Terminal - índice", true)]
    [MenuItem(Menu + "Testar no Play/CAM 02 com chiado forte", true)]
    [MenuItem(Menu + "Testar no Play/CAM 03 limpa", true)]
    [MenuItem(Menu + "Testar no Play/Diminuir chiado (0.3)", true)]
    private static bool SoNoPlay() { return EditorApplication.isPlaying; }

    // ================================================================ montagem

    private static void Montar(bool recriarPrefabs)
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            throw new System.InvalidOperationException("Pare o jogo antes de montar a base dos puzzles.");

        CriarPasta(PastaPrefabs);
        CriarPasta(PastaDados);
        int criados = 0;
        if (recriarPrefabs || !Existe(CaminhoTerminal)) { CriarTerminal(); criados++; }
        if (recriarPrefabs || !Existe(CaminhoOverlay)) { CriarOverlay(); criados++; }
        if (!Existe(CaminhoVisao)) { CriarFragmentoVisao(); criados++; }
        if (!Existe(CaminhoIndice)) { CriarFragmentoIndice(); criados++; }
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[Puzzles] Base dos puzzles pronta (" + criados + " arquivo(s) criado(s)).");
    }

    private static bool Existe(string caminho) => AssetDatabase.LoadMainAssetAtPath(caminho) != null;

    private static void CriarPasta(string caminho)
    {
        if (AssetDatabase.IsValidFolder(caminho)) return;
        string pai = System.IO.Path.GetDirectoryName(caminho).Replace('\\', '/');
        CriarPasta(pai);
        AssetDatabase.CreateFolder(pai, System.IO.Path.GetFileName(caminho));
    }

    // ---------------------------------------------------------------- terminal

    private static void CriarTerminal()
    {
        GameObject raiz = NovoCanvas("TerminalBIA", 31400);
        TerminalBIA terminal = raiz.AddComponent<TerminalBIA>();

        Esticar(Painel("Escurecer", raiz.transform, new Color(0f, 0f, 0f, 0.78f)), Vector2.zero, Vector2.zero);

        RectTransform janela = Painel("Janela", raiz.transform, new Color(0.03f, 0.06f, 0.08f, 0.97f));
        janela.anchorMin = janela.anchorMax = new Vector2(0.5f, 0.5f);
        janela.sizeDelta = new Vector2(1040f, 600f);
        Outline borda = janela.gameObject.AddComponent<Outline>();
        borda.effectColor = new Color(0.3f, 0.85f, 0.6f, 0.55f);
        borda.effectDistance = new Vector2(2f, -2f);

        RectTransform barra = Painel("Barra", janela, new Color(0.07f, 0.2f, 0.15f, 1f));
        barra.anchorMin = new Vector2(0f, 1f); barra.anchorMax = Vector2.one;
        barra.offsetMin = new Vector2(0f, -40f); barra.offsetMax = Vector2.zero;
        terminal.titulo = Texto("Titulo", barra, 18f, TextAlignmentOptions.Left, new Color(0.55f, 1f, 0.75f), FontStyles.Bold);
        Esticar(terminal.titulo.rectTransform, new Vector2(16f, 0f), new Vector2(-16f, 0f));

        GameObject area = new GameObject("AreaHistorico", typeof(RectTransform), typeof(RectMask2D));
        area.transform.SetParent(janela, false);
        RectTransform areaRt = area.GetComponent<RectTransform>();
        Esticar(areaRt, new Vector2(24f, 92f), new Vector2(-24f, -54f));
        terminal.historico = Texto("Historico", areaRt, 20f, TextAlignmentOptions.BottomLeft, Color.white, FontStyles.Normal);
        Esticar(terminal.historico.rectTransform, Vector2.zero, Vector2.zero);
        terminal.historico.overflowMode = TextOverflowModes.Overflow;

        RectTransform separador = Painel("Separador", janela, new Color(0.3f, 0.85f, 0.6f, 0.35f));
        Rodape(separador, 82f, 84f);

        terminal.linhaDigitada = Texto("LinhaDigitada", janela, 21f, TextAlignmentOptions.Left, Color.white, FontStyles.Normal);
        Rodape(terminal.linhaDigitada.rectTransform, 44f, 78f);
        terminal.linhaDigitada.textWrappingMode = TextWrappingModes.NoWrap;
        terminal.linhaDigitada.overflowMode = TextOverflowModes.Overflow;

        terminal.rodape = Texto("Rodape", janela, 14f, TextAlignmentOptions.Left, new Color(0.6f, 0.68f, 0.76f), FontStyles.Normal);
        Rodape(terminal.rodape.rectTransform, 10f, 36f);

        terminal.titulo.text = terminal.textoTitulo;
        terminal.rodape.text = terminal.textoRodape;
        terminal.historico.text = "";
        terminal.linhaDigitada.text = terminal.prefixoJogador + "_";

        PrefabUtility.SaveAsPrefabAsset(raiz, CaminhoTerminal);
        Object.DestroyImmediate(raiz);
    }

    // ---------------------------------------------------------------- overlay de câmera

    private static void CriarOverlay()
    {
        GameObject raiz = NovoCanvas("OverlayCamera", 30990);
        ModoCamera cam = raiz.AddComponent<ModoCamera>();

        cam.tom = Painel("Tom", raiz.transform, cam.corTom).GetComponent<Image>();
        Esticar(cam.tom.rectTransform, Vector2.zero, Vector2.zero);
        cam.chiado = ImagemCrua("Chiado", raiz.transform);
        cam.linhas = ImagemCrua("Linhas", raiz.transform);

        Color branco = new Color(1f, 1f, 1f, 0.85f);
        Canto(raiz.transform, "CantoSupEsq", new Vector2(0f, 1f), 1f, -1f, branco);
        Canto(raiz.transform, "CantoSupDir", new Vector2(1f, 1f), -1f, -1f, branco);
        Canto(raiz.transform, "CantoInfEsq", new Vector2(0f, 0f), 1f, 1f, branco);
        Canto(raiz.transform, "CantoInfDir", new Vector2(1f, 0f), -1f, 1f, branco);

        RectTransform ponto = Painel("PontoRec", raiz.transform, new Color(0.95f, 0.15f, 0.15f, 1f));
        ponto.anchorMin = ponto.anchorMax = new Vector2(0f, 1f);
        ponto.sizeDelta = new Vector2(16f, 16f);
        ponto.anchoredPosition = new Vector2(56f, -50f);
        cam.pontoRec = ponto.GetComponent<Image>();

        cam.textoRec = Texto("TextoRec", raiz.transform, 22f, TextAlignmentOptions.Left, Color.white, FontStyles.Bold);
        Canto(cam.textoRec.rectTransform, new Vector2(0f, 1f), new Vector2(72f, -64f), new Vector2(220f, -36f));
        cam.textoRec.text = "REC";

        cam.textoCamera = Texto("TextoCamera", raiz.transform, 22f, TextAlignmentOptions.Right, Color.white, FontStyles.Bold);
        cam.textoCamera.rectTransform.anchorMin = new Vector2(0.4f, 1f);
        cam.textoCamera.rectTransform.anchorMax = new Vector2(1f, 1f);
        cam.textoCamera.rectTransform.offsetMin = new Vector2(0f, -64f);
        cam.textoCamera.rectTransform.offsetMax = new Vector2(-48f, -36f);
        cam.textoCamera.text = "CAM 00";

        cam.textoHorario = Texto("TextoHorario", raiz.transform, 20f, TextAlignmentOptions.Left, Color.white, FontStyles.Normal);
        cam.textoHorario.rectTransform.anchorMin = Vector2.zero;
        cam.textoHorario.rectTransform.anchorMax = new Vector2(0.5f, 0f);
        cam.textoHorario.rectTransform.offsetMin = new Vector2(48f, 34f);
        cam.textoHorario.rectTransform.offsetMax = new Vector2(0f, 62f);
        cam.textoHorario.text = cam.data + "   00:00:00";

        cam.textoLegenda = Texto("TextoLegenda", raiz.transform, 26f, TextAlignmentOptions.Center, new Color(1f, 0.88f, 0.4f), FontStyles.Bold);
        cam.textoLegenda.rectTransform.anchorMin = new Vector2(0.2f, 0f);
        cam.textoLegenda.rectTransform.anchorMax = new Vector2(0.8f, 0f);
        cam.textoLegenda.rectTransform.offsetMin = new Vector2(0f, 76f);
        cam.textoLegenda.rectTransform.offsetMax = new Vector2(0f, 116f);
        cam.textoLegenda.text = "";

        cam.textoRodape = Texto("TextoRodape", raiz.transform, 16f, TextAlignmentOptions.Right, new Color(0.85f, 0.9f, 0.95f, 0.85f), FontStyles.Normal);
        cam.textoRodape.rectTransform.anchorMin = new Vector2(0.5f, 0f);
        cam.textoRodape.rectTransform.anchorMax = new Vector2(1f, 0f);
        cam.textoRodape.rectTransform.offsetMin = new Vector2(0f, 34f);
        cam.textoRodape.rectTransform.offsetMax = new Vector2(-48f, 60f);
        cam.textoRodape.text = cam.textoSair;

        PrefabUtility.SaveAsPrefabAsset(raiz, CaminhoOverlay);
        Object.DestroyImmediate(raiz);
    }

    // ---------------------------------------------------------------- fragmentos

    private static void CriarFragmentoVisao()
    {
        FragmentoBIA f = ScriptableObject.CreateInstance<FragmentoBIA>();
        f.nome = "visao";
        f.nomeExibido = "VISÃO";
        f.chave = "4R7B";
        f.nivelAjuda = NivelAjuda.Completa;
        f.apresentacao = new[]
        {
            "Paulo? Este é o meu terminal de restauração. Vou te explicar o comando parte por parte.",
            "restaurar  = a ação. Diz ao sistema que você quer reconstruir uma memória.",
            "--fragmento visao  = qual memória. Este fragmento se chama visao.",
            "--chave ????  = o código de 4 caracteres que prova que o registro é verdadeiro.",
            "Tudo junto, separado por espaços:  restaurar --fragmento visao --chave ????",
            "Se travar, digite: dica"
        };
        f.dicas = new[]
        {
            "A chave está gravada na imagem da CAM 02, mas só aparece quando a câmera estiver calibrada.",
            "Compare a imagem da câmera com o banheiro de verdade. São 3 diferenças.",
            "O espelho inverte tudo. Leia a chave como ela seria fora do espelho."
        };
        f.respostaSucesso = new[]
        {
            "...Imagem recebida. Eu consigo ver as câmeras de novo, Paulo.",
            "Preciso te contar uma coisa: antes disso, eu posso ter te passado informações erradas.",
            "A corrupção mexe no que eu digo. Daqui para frente, confira tudo o que eu sugerir."
        };
        AssetDatabase.CreateAsset(f, CaminhoVisao);
    }

    private static void CriarFragmentoIndice()
    {
        FragmentoBIA f = ScriptableObject.CreateInstance<FragmentoBIA>();
        f.nome = "indice";
        f.nomeExibido = "ÍNDICE";
        f.chave = "7Q2K9X";
        f.nivelAjuda = NivelAjuda.Reduzida;
        f.apresentacao = new[]
        {
            "Mesmo formato da última restauração. Desta vez eu vou explicar menos.",
            "E lembre: o que eu disser pode estar corrompido."
        };
        f.dicas = new[]
        {
            "O nome do fragmento está no topo da tela do catálogo.",
            "Cada registro corrigido mostra uma parte da chave. Junte as partes na ordem dos livros, de cima para baixo.",
            "Acho que é:  restaurar --fragmento indise --chave 9X2K7Q  ...não. Não use isso sem conferir com o catálogo."
        };
        f.respostaSucesso = new[]
        {
            "Índice reconstruído. Eu sei de novo onde cada livro deveria estar.",
            "As estantes do Acervo foram liberadas no meu sistema."
        };
        f.marcarAoRestaurar = "acervo_liberado";
        AssetDatabase.CreateAsset(f, CaminhoIndice);
    }

    // ---------------------------------------------------------------- ajudantes de UI

    private static GameObject NovoCanvas(string nome, int ordem)
    {
        GameObject go = new GameObject(nome, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(CanvasGroup));
        Canvas canvas = go.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = ordem;
        CanvasScaler escala = go.GetComponent<CanvasScaler>();
        escala.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        escala.referenceResolution = new Vector2(1280f, 720f);
        escala.matchWidthOrHeight = 0.5f;
        CanvasGroup grupo = go.GetComponent<CanvasGroup>();
        grupo.blocksRaycasts = false;
        grupo.interactable = false;
        return go;
    }

    private static RectTransform Painel(string nome, Transform pai, Color cor)
    {
        GameObject go = new GameObject(nome, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(pai, false);
        Image img = go.GetComponent<Image>();
        img.color = cor;
        img.raycastTarget = false;
        return go.GetComponent<RectTransform>();
    }

    private static RawImage ImagemCrua(string nome, Transform pai)
    {
        GameObject go = new GameObject(nome, typeof(RectTransform), typeof(RawImage));
        go.transform.SetParent(pai, false);
        RawImage img = go.GetComponent<RawImage>();
        img.raycastTarget = false;
        Esticar(img.rectTransform, Vector2.zero, Vector2.zero);
        return img;
    }

    private static TextMeshProUGUI Texto(string nome, Transform pai, float tamanho, TextAlignmentOptions alinhamento, Color cor, FontStyles estilo)
    {
        GameObject go = new GameObject(nome, typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(pai, false);
        TextMeshProUGUI t = go.GetComponent<TextMeshProUGUI>();
        if (TMP_Settings.defaultFontAsset != null) t.font = TMP_Settings.defaultFontAsset;
        t.fontSize = tamanho;
        t.alignment = alinhamento;
        t.color = cor;
        t.fontStyle = estilo;
        t.richText = true;
        t.raycastTarget = false;
        t.textWrappingMode = TextWrappingModes.Normal;
        return t;
    }

    private static void Esticar(RectTransform r, Vector2 minimo, Vector2 maximo)
    {
        r.anchorMin = Vector2.zero;
        r.anchorMax = Vector2.one;
        r.offsetMin = minimo;
        r.offsetMax = maximo;
    }

    private static void Rodape(RectTransform r, float baixo, float cima)
    {
        r.anchorMin = Vector2.zero;
        r.anchorMax = new Vector2(1f, 0f);
        r.offsetMin = new Vector2(24f, baixo);
        r.offsetMax = new Vector2(-24f, cima);
    }

    private static void Canto(RectTransform r, Vector2 ancora, Vector2 minimo, Vector2 maximo)
    {
        r.anchorMin = r.anchorMax = ancora;
        r.offsetMin = minimo;
        r.offsetMax = maximo;
    }

    /// <summary>Cantoneira de câmera: uma barra horizontal e uma vertical.</summary>
    private static void Canto(Transform pai, string nome, Vector2 ancora, float sx, float sy, Color cor)
    {
        const float margem = 28f, comprimento = 64f, espessura = 4f;
        GameObject grupo = new GameObject(nome, typeof(RectTransform));
        grupo.transform.SetParent(pai, false);
        RectTransform g = grupo.GetComponent<RectTransform>();
        g.anchorMin = g.anchorMax = ancora;
        g.sizeDelta = Vector2.zero;
        g.anchoredPosition = new Vector2(margem * sx, margem * sy);

        RectTransform h = Painel("H", g, cor);
        h.anchorMin = h.anchorMax = Vector2.zero;
        h.pivot = new Vector2(sx > 0 ? 0f : 1f, sy > 0 ? 0f : 1f);
        h.sizeDelta = new Vector2(comprimento, espessura);
        h.anchoredPosition = Vector2.zero;

        RectTransform v = Painel("V", g, cor);
        v.anchorMin = v.anchorMax = Vector2.zero;
        v.pivot = h.pivot;
        v.sizeDelta = new Vector2(espessura, comprimento);
        v.anchoredPosition = Vector2.zero;
    }
}
