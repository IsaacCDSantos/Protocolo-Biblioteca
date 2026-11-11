using ProtocoloBiblioteca.Dialogos;
using ProtocoloBiblioteca.Puzzles;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Monta o PUZZLE 2 (catálogo) na cena SalaConsulta. Reproduzível: recria o objeto "PuzzleCatalogo"
/// se ele já existir. Fora isso, só desliga (não apaga) a InteracaoNarrativa do "Terminal de catálogo".
/// </summary>
public static class MontarPuzzleConsulta
{
    private const string CaminhoCena = "Assets/Scenes/SalaConsulta.unity";

    [MenuItem("Tools/Protocolo Biblioteca/Puzzles/3. Montar puzzle do catálogo", priority = 3)]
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

        GameObject antigo = GameObject.Find("PuzzleCatalogo");
        if (antigo != null) Object.DestroyImmediate(antigo);

        GameObject raiz = new GameObject("PuzzleCatalogo");
        PuzzleCatalogo puzzle = raiz.AddComponent<PuzzleCatalogo>();
        puzzle.fragmento = AssetDatabase.LoadAssetAtPath<FragmentoBIA>(MontarPuzzles.CaminhoIndice);

        GameObject computador = GameObject.Find("Terminal de catálogo");
        if (computador != null)
        {
            puzzle.computador = computador.transform;
            InteracaoNarrativa antiga = computador.GetComponent<InteracaoNarrativa>();
            if (antiga != null) antiga.enabled = false; // só desligada: marque de novo para voltar ao diálogo antigo
        }
        puzzle.alcance = 1.1f;

        puzzle.registros = new[]
        {
            new RegistroCatalogo { titulo = "Algoritmos e Estruturas de Dados", codigo = "005.1 ALG", estante = 1, prateleira = 3, campoCorrompido = CampoCorrompido.Prateleira, parteDaChave = "7Q" },
            new RegistroCatalogo { titulo = "Redes de Computadores", codigo = "004.6 RED", estante = 2, prateleira = 2, campoCorrompido = CampoCorrompido.Estante, parteDaChave = "2K" },
            new RegistroCatalogo { titulo = "Teoria da Computação", codigo = "511.3 TEO", estante = 2, prateleira = 5, campoCorrompido = CampoCorrompido.Prateleira, parteDaChave = "9X" }
        };

        // Anotação em tinta invisível no chão, visível só na CAM 03.
        GameObject nota = new GameObject("AnotacaoTintaInvisivel", typeof(TextMeshPro));
        nota.transform.SetParent(raiz.transform, false);
        nota.transform.position = new Vector3(0.9f, -1.1f, 0f);
        nota.transform.rotation = Quaternion.Euler(0f, 0f, 8f);
        TextMeshPro texto = nota.GetComponent<TextMeshPro>();
        if (TMP_Settings.defaultFontAsset != null) texto.font = TMP_Settings.defaultFontAsset;
        texto.fontSize = 3.6f;
        texto.fontStyle = FontStyles.Bold | FontStyles.Italic;
        texto.alignment = TextAlignmentOptions.Left;
        texto.color = new Color(0.8f, 0.58f, 1f, 0.92f);
        texto.rectTransform.sizeDelta = new Vector2(5f, 1.8f);
        texto.textWrappingMode = TextWrappingModes.NoWrap;
        texto.sortingOrder = 1;
        texto.text = "ultima consulta:";
        ObjetoDeCamera naCamera = nota.AddComponent<ObjetoDeCamera>();
        naCamera.aparecer = ObjetoDeCamera.Quando.SoNaCamera;
        naCamera.somenteCamera = 3;
        puzzle.anotacao = texto;

        EditorSceneManager.MarkSceneDirty(cena);
        EditorSceneManager.SaveScene(cena);
        Debug.Log("[Puzzles] Puzzle do catálogo montado na cena SalaConsulta.");
    }
}
