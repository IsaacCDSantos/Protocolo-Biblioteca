using ProtocoloBiblioteca.Dialogos;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Configuração reproduzível dos pontos sobre os fundos atuais.</summary>
public static class ConfiguradorDialogos
{
    [MenuItem("Tools/Protocolo Biblioteca/Configurar diálogos nas cenas")]
    public static void Configurar()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            throw new System.InvalidOperationException("Pare o jogo antes de configurar os diálogos.");
        for (int i = 0; i < SceneManager.sceneCount; i++)
            if (SceneManager.GetSceneAt(i).isDirty)
                throw new System.InvalidOperationException("Salve as cenas abertas antes de configurar os diálogos.");

        string path = "Assets/Sprites/Personagem/PauloDormindoCostas.png";
        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer != null)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 600f;
            importer.alphaIsTransparency = true;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
        }

        Scene inicial = EditorSceneManager.OpenScene("Assets/Scenes/CenaInicial.unity");
        GameObject raiz = Raiz();
        AberturaBiblioteca abertura = raiz.GetComponent<AberturaBiblioteca>();
        if (abertura == null) abertura = raiz.AddComponent<AberturaBiblioteca>();
        abertura.poseDormindo = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        Ponto(raiz, "Mesa de estudos", "mesa", "Examinar mesa", 7.9734f, -1.6242f, 1.5f);
        Ponto(raiz, "Saída principal", "saida_fechada", "Tentar abrir", -5.1469f, 1.3904f, 0.85f);
        Ponto(raiz, "Estante do fundo", "estante_catalogo", "Examinar livros", -0.7875f, -0.6275f, 1.25f);
        Ponto(raiz, "Estante central", "estante_livros", "Examinar livros", -3.5578f, -1.5996f, 1.2f);
        Ponto(raiz, "Estante da frente", "estante_consulta", "Examinar livros", -6.1594f, -2.7193f, 1.2f);
        Ponto(raiz, "Janelas", "janela", "Olhar lá fora", -8.4094f, -0.6645f, 1.3f);
        Ponto(raiz, "Banco", "banco", "Examinar banco", -7.6359f, -0.3814f, 1.2f);
        Ponto(raiz, "Planta", "planta", "Examinar planta", 4.2188f, -2.8916f, 1.1f);
        EditorSceneManager.MarkSceneDirty(inicial);
        EditorSceneManager.SaveScene(inicial);

        Scene sala = EditorSceneManager.OpenScene("Assets/Scenes/SalaBIA.unity");
        raiz = Raiz();
        InteracaoNarrativa terminal = Ponto(raiz, "Terminal BIA", "", "Conversar com BIA", -2.7f, 1.05f, 1.65f);
        terminal.terminalBia = true;
        Ponto(raiz, "Papéis do terminal", "aviso", "Ler anotação", -0.8f, 1.6f, 0.85f);
        Ponto(raiz, "Mesa central", "cadernos", "Examinar cadernos", 0f, -1.15f, 1.2f);
        Ponto(raiz, "Computador desligado", "computador", "Examinar computador", -4.4f, -2.1f, 1.2f);
        Ponto(raiz, "Servidores", "servidores", "Examinar servidores", 1.4f, 1.3f, 1.3f);
        Ponto(raiz, "Sofá", "sofa", "Examinar sofá", 4.5f, -0.3f, 1.35f);
        Ponto(raiz, "Janela da sala", "janela", "Olhar lá fora", 4.2f, 1.6f, 1.2f);
        EditorSceneManager.MarkSceneDirty(sala);
        EditorSceneManager.SaveScene(sala);
        EditorSceneManager.OpenScene("Assets/Scenes/CenaInicial.unity");
        AssetDatabase.SaveAssets();
        Debug.Log("[Diálogos] Abertura, BIA e 14 pontos de observação configurados nas duas cenas.");
    }

    private static GameObject Raiz()
    {
        GameObject raiz = GameObject.Find("DialogosDaCena");
        if (raiz == null) raiz = new GameObject("DialogosDaCena");
        if (raiz.GetComponent<SistemaDialogo>() == null) raiz.AddComponent<SistemaDialogo>();
        return raiz;
    }

    private static InteracaoNarrativa Ponto(GameObject raiz, string nome, string id, string rotulo, float x, float y, float alcance)
    {
        Transform existente = raiz.transform.Find(nome);
        GameObject go = existente != null ? existente.gameObject : new GameObject(nome);
        if (existente == null)
        {
            go.transform.SetParent(raiz.transform);
            go.transform.position = new Vector3(x, y, 0f);
        }
        InteracaoNarrativa ponto = go.GetComponent<InteracaoNarrativa>();
        if (ponto == null) ponto = go.AddComponent<InteracaoNarrativa>();
        ponto.conversaId = id;
        ponto.rotulo = rotulo;
        ponto.alcance = alcance;
        return ponto;
    }
}
