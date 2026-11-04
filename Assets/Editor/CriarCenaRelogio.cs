using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Cria automaticamente a Cena_Relogio e o prefab Relogio.
/// Coloque este arquivo em Assets/Editor/.
/// Uso: menu Tools > Protocolo Biblioteca > Criar Cena do Relógio.
/// Requer: RelogioPuzzle.cs no projeto e os PNGs em Assets/Sprites/Relogio/.
/// </summary>
public static class CriarCenaRelogio
{
    // Ajuste aqui se o seu cenário usar outro Pixels Per Unit
    private const float PixelsPerUnit = 16f;

    private const string PastaSprites = "Assets/Sprites/Relogio";
    private const string PastaCenas = "Assets/Scenes";
    private const string PastaPrefabs = "Assets/Prefabs";

    private static readonly string[] NomesSprites =
    {
        "mostrador", "ponteiro_hora", "ponteiro_minuto",
        "compartimento_fechado", "compartimento_aberto", "fragmento_memoria"
    };

    [MenuItem("Tools/Protocolo Biblioteca/Criar Cena do Relógio")]
    public static void Criar()
    {
        // 1) Confere se os PNGs estão no lugar certo
        var faltando = new List<string>();
        foreach (string nome in NomesSprites)
        {
            string caminho = $"{PastaSprites}/{nome}.png";
            if (AssetImporter.GetAtPath(caminho) as TextureImporter == null) faltando.Add(nome + ".png");
        }
        if (faltando.Count > 0)
        {
            EditorUtility.DisplayDialog("Sprites não encontrados",
                $"Coloque estes arquivos em {PastaSprites}/ e tente de novo:\n\n" + string.Join("\n", faltando), "OK");
            return;
        }

        // 2) Configura a importação (pixel art: Point, sem compressão, pivot no centro)
        foreach (string nome in NomesSprites) ConfigurarSprite($"{PastaSprites}/{nome}.png");
        AssetDatabase.Refresh();

        Sprite sprMostrador = Carregar("mostrador");
        Sprite sprHora = Carregar("ponteiro_hora");
        Sprite sprMinuto = Carregar("ponteiro_minuto");
        Sprite sprFechado = Carregar("compartimento_fechado");
        Sprite sprAberto = Carregar("compartimento_aberto");
        Sprite sprFragmento = Carregar("fragmento_memoria");

        // 3) Nova cena
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        Scene cena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // 4) Câmera ortográfica com fundo bege (parede provisória)
        var camGO = new GameObject("Main Camera") { tag = "MainCamera" };
        var cam = camGO.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 4.5f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.725f, 0.659f, 0.533f);
        camGO.transform.position = new Vector3(3f, 0f, -10f);
        camGO.AddComponent<AudioListener>();

        // 5) Hierarquia do relógio (a raiz fica no centro do mostrador)
        var raiz = new GameObject("Relogio");
        SpriteRenderer mostrador = CriarSprite(raiz.transform, "Mostrador", sprMostrador, Vector3.zero, 1);
        SpriteRenderer hora = CriarSprite(raiz.transform, "PonteiroHora", sprHora, Vector3.zero, 2);
        SpriteRenderer minuto = CriarSprite(raiz.transform, "PonteiroMinuto", sprMinuto, Vector3.zero, 3);
        SpriteRenderer compartimento = CriarSprite(raiz.transform, "Compartimento", sprFechado, new Vector3(6f, 0f, 0f), 0);
        SpriteRenderer fragmento = CriarSprite(compartimento.transform, "Fragmento", sprFragmento, Vector3.zero, 2);
        fragmento.gameObject.SetActive(false);

        var audio = raiz.AddComponent<AudioSource>();
        audio.playOnAwake = false;

        // 6) Script do puzzle com todas as referências já ligadas
        var puzzle = raiz.AddComponent<RelogioPuzzle>();
        var so = new SerializedObject(puzzle);
        so.FindProperty("ponteiroHora").objectReferenceValue = hora.transform;
        so.FindProperty("ponteiroMinuto").objectReferenceValue = minuto.transform;
        so.FindProperty("centro").objectReferenceValue = mostrador.transform;
        so.FindProperty("cameraPrincipal").objectReferenceValue = cam;
        so.FindProperty("compartimento").objectReferenceValue = compartimento;
        so.FindProperty("spriteFechado").objectReferenceValue = sprFechado;
        so.FindProperty("spriteAberto").objectReferenceValue = sprAberto;
        so.FindProperty("fragmento").objectReferenceValue = fragmento.gameObject;
        so.FindProperty("fonteAudio").objectReferenceValue = audio;
        so.FindProperty("abrirAoIniciar").boolValue = true;
        so.ApplyModifiedPropertiesWithoutUndo();

        // 6b) Gerenciador de tempo (fica na cena, fora do prefab do relógio)
        var tempoGO = new GameObject("TempoDoJogo");
        tempoGO.AddComponent<TempoDoJogo>();

        // 7) Salva prefab e cena
        GarantirPasta(PastaPrefabs);
        GarantirPasta(PastaCenas);
        PrefabUtility.SaveAsPrefabAssetAndConnect(raiz, $"{PastaPrefabs}/Relogio.prefab", InteractionMode.AutomatedAction);
        EditorSceneManager.SaveScene(cena, $"{PastaCenas}/Cena_Relogio.unity");
        AssetDatabase.SaveAssets();

        Selection.activeGameObject = raiz;
        EditorUtility.DisplayDialog("Pronto!",
            "Cena_Relogio e o prefab Relogio foram criados.\n\n" +
            "Aperte Play: clique no mostrador e arraste para mover os ponteiros. " +
            "Enter confirma o horário.", "OK");
    }

    private static void ConfigurarSprite(string caminho)
    {
        var imp = (TextureImporter)AssetImporter.GetAtPath(caminho);
        imp.textureType = TextureImporterType.Sprite;
        imp.spriteImportMode = SpriteImportMode.Single;
        imp.spritePixelsPerUnit = PixelsPerUnit;
        imp.filterMode = FilterMode.Point;
        imp.textureCompression = TextureImporterCompression.Uncompressed;
        imp.mipmapEnabled = false;
        imp.alphaIsTransparency = true;

        var cfg = new TextureImporterSettings();
        imp.ReadTextureSettings(cfg);
        cfg.spriteAlignment = (int)SpriteAlignment.Center;
        imp.SetTextureSettings(cfg);

        imp.SaveAndReimport();
    }

    private static Sprite Carregar(string nome) =>
        AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaSprites}/{nome}.png");

    private static SpriteRenderer CriarSprite(Transform pai, string nome, Sprite sprite, Vector3 posLocal, int ordem)
    {
        var go = new GameObject(nome);
        go.transform.SetParent(pai, false);
        go.transform.localPosition = posLocal;
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = ordem;
        return sr;
    }

    private static void GarantirPasta(string caminho)
    {
        if (AssetDatabase.IsValidFolder(caminho)) return;
        string pai = Path.GetDirectoryName(caminho).Replace('\\', '/');
        GarantirPasta(pai);
        AssetDatabase.CreateFolder(pai, Path.GetFileName(caminho));
    }
}
