using ProtocoloBiblioteca.Dialogos;
using ProtocoloBiblioteca.Itens;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Monta a demo do inventário na cena aberta: um livro para pegar numa estante que já existe.
/// Enquanto o livro está lá, a estante mostra "[E] Pegar Livro antigo"; depois volta ao diálogo normal.
/// Menu: Tools > Protocolo Biblioteca > Criar livro na estante (cena aberta)
/// Pode rodar de novo sem duplicar. Também remove a chave/porta da versão anterior da demo.
/// </summary>
public static class MontarDemoInventario
{
    // Ordem de preferência das estantes criadas pelo ConfiguradorDialogos.
    private static readonly string[] Estantes = { "Estante central", "Estante do fundo", "Estante da frente" };

    [MenuItem("Tools/Protocolo Biblioteca/Criar livro na estante (cena aberta)")]
    public static void Montar()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorUtility.DisplayDialog("Inventário", "Pare o jogo (botão Play) antes de montar a demo.", "OK");
            return;
        }

        InteracaoNarrativa estante = AcharEstante();
        if (estante == null)
        {
            EditorUtility.DisplayDialog("Inventário",
                "Não achei nenhuma estante com diálogo nesta cena.\nAbra a CenaInicial e tente de novo.", "OK");
            return;
        }

        GameObject raiz = GameObject.Find("InventarioDaCena");
        if (raiz == null)
        {
            raiz = new GameObject("InventarioDaCena");
            Undo.RegisterCreatedObjectUndo(raiz, "Criar livro na estante");
        }

        // Limpa a versão anterior da demo (chave + porta)
        foreach (string antigo in new[] { "Chave da sala", "Porta trancada", "Tranca_Porta_BIA" })
        {
            Transform t = raiz.transform.Find(antigo);
            if (t != null) Undo.DestroyObjectImmediate(t.gameObject);
        }
        if (AssetDatabase.IsValidFolder("Assets/Sprites/Inventario"))
            AssetDatabase.DeleteAsset("Assets/Sprites/Inventario");

        // Livro: invisível, no mesmo ponto da estante (a própria estante é o visual)
        Transform existente = raiz.transform.Find("Livro na estante");
        GameObject livro;
        if (existente != null)
        {
            livro = existente.gameObject;
        }
        else
        {
            livro = new GameObject("Livro na estante");
            Undo.RegisterCreatedObjectUndo(livro, "Criar livro na estante");
            livro.transform.SetParent(raiz.transform);
        }
        livro.transform.position = estante.transform.position;

        ItemColetavel item = livro.GetComponent<ItemColetavel>();
        if (item == null) item = Undo.AddComponent<ItemColetavel>(livro);
        item.itemId = "livro_antigo";
        item.nomeItem = "Livro antigo";
        item.rotulo = "Pegar livro";
        item.alcance = estante.alcance;
        item.flutuar = false;
        item.substituir = estante;

        EditorUtility.SetDirty(item);
        EditorSceneManager.MarkSceneDirty(raiz.scene);
        Selection.activeGameObject = livro;
        Debug.Log("[Inventário] Livro colocado na '" + estante.name + "'. Salve a cena (Ctrl+S) e dê Play.");
    }

    private static InteracaoNarrativa AcharEstante()
    {
        GameObject dialogos = GameObject.Find("DialogosDaCena");
        if (dialogos == null) return null;

        foreach (string nome in Estantes)
        {
            Transform t = dialogos.transform.Find(nome);
            if (t != null && t.GetComponent<InteracaoNarrativa>() != null) return t.GetComponent<InteracaoNarrativa>();
        }
        foreach (InteracaoNarrativa i in dialogos.GetComponentsInChildren<InteracaoNarrativa>(true))
            if (i.name.Contains("Estante")) return i;
        return null;
    }
}
