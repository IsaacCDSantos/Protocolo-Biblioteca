using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class SalaBIACollisions
{
    private struct Footprint
    {
        public string name;
        public Vector2[] pixels;
        public Footprint(string name, params Vector2[] pixels) { this.name = name; this.pixels = pixels; }
    }

    [MenuItem("Tools/Protocolo Biblioteca/Sala BIA/Ajustar colisões da sala e salvar")]
    private static void Apply()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (scene.name != "SalaBIA")
        {
            EditorUtility.DisplayDialog("Colisões Sala BIA", "Abra a cena SalaBIA para aplicar as formas de colisão.", "OK");
            return;
        }

        GameObject background = GameObject.Find("Fundo_SalaBIA");
        if (background == null || background.GetComponent<SpriteRenderer>()?.sprite == null)
        {
            EditorUtility.DisplayDialog("Colisões Sala BIA", "O objeto Fundo_SalaBIA ou seu sprite não foi encontrado.", "OK");
            return;
        }

        Sprite sprite = background.GetComponent<SpriteRenderer>().sprite;
        PolygonCollider2D obstacles = background.GetComponent<PolygonCollider2D>();
        if (obstacles == null) obstacles = Undo.AddComponent<PolygonCollider2D>(background);
        Undo.RecordObject(obstacles, "Ajustar colisões da Sala BIA");

        var shapes = new List<Footprint>
        {
            // Formas seguem a base projetada de cada objeto; os corredores ficam desimpedidos.
            new Footprint("Mesa de operação", new Vector2(405,366), new Vector2(645,400), new Vector2(751,340), new Vector2(751,394), new Vector2(651,439), new Vector2(405,409)),
            new Footprint("Racks de servidor", new Vector2(790,338), new Vector2(1022,360), new Vector2(1022,435), new Vector2(790,413)),
            new Footprint("Vaso ao lado dos racks", new Vector2(1042,397), new Vector2(1092,400), new Vector2(1099,448), new Vector2(1045,455)),
            new Footprint("Mesa central e cadeiras", new Vector2(551,552), new Vector2(644,508), new Vector2(724,479), new Vector2(807,460), new Vector2(940,502), new Vector2(933,551), new Vector2(884,579), new Vector2(865,621), new Vector2(813,644), new Vector2(768,676), new Vector2(705,704), new Vector2(642,676), new Vector2(615,640), new Vector2(552,610)),
            new Footprint("Sofá", new Vector2(1127,449), new Vector2(1160,424), new Vector2(1203,435), new Vector2(1247,451), new Vector2(1294,458), new Vector2(1334,480), new Vector2(1341,525), new Vector2(1314,557), new Vector2(1260,567), new Vector2(1213,550), new Vector2(1166,554), new Vector2(1130,532)),
            new Footprint("Mesa de centro", new Vector2(1125,526), new Vector2(1218,517), new Vector2(1311,543), new Vector2(1303,578), new Vector2(1238,594), new Vector2(1127,565)),
            new Footprint("Planta junto à janela", new Vector2(1400,505), new Vector2(1455,500), new Vector2(1464,552), new Vector2(1405,560)),
            new Footprint("Estante frontal esquerda", new Vector2(12,604), new Vector2(48,578), new Vector2(344,690), new Vector2(368,719), new Vector2(344,762), new Vector2(16,654)),
            new Footprint("Bancada frontal e computador", new Vector2(243,701), new Vector2(351,732), new Vector2(460,785), new Vector2(462,824), new Vector2(386,849), new Vector2(243,789)),
            new Footprint("Frigobar frontal", new Vector2(371,784), new Vector2(449,774), new Vector2(462,850), new Vector2(378,867)),
            new Footprint("Estante frontal inferior", new Vector2(553,850), new Vector2(604,828), new Vector2(717,878), new Vector2(726,913), new Vector2(689,945), new Vector2(567,911)),
            new Footprint("Vaso esquerdo", new Vector2(49,529), new Vector2(91,535), new Vector2(96,576), new Vector2(53,572)),
            new Footprint("Vaso inferior", new Vector2(510,868), new Vector2(560,873), new Vector2(565,925), new Vector2(515,916)),
            // Faixas sólidas das paredes do fundo; a porta fechada também bloqueia passagem.
            new Footprint("Parede superior esquerda e porta", new Vector2(0,0), new Vector2(780,0), new Vector2(780,205), new Vector2(650,230), new Vector2(450,295), new Vector2(335,330), new Vector2(335,470), new Vector2(215,420), new Vector2(0,465)),
            new Footprint("Parede superior da janela", new Vector2(780,0), new Vector2(1535,0), new Vector2(1535,465), new Vector2(1450,445), new Vector2(1300,395), new Vector2(1120,345), new Vector2(1000,300), new Vector2(850,245), new Vector2(780,205))
        };

        obstacles.pathCount = shapes.Count;
        float height = sprite.rect.height;
        Vector2 pivot = sprite.pivot;
        float ppu = sprite.pixelsPerUnit;
        for (int i = 0; i < shapes.Count; i++)
        {
            Vector2[] path = new Vector2[shapes[i].pixels.Length];
            for (int j = 0; j < path.Length; j++)
            {
                Vector2 pixel = shapes[i].pixels[j];
                path[j] = new Vector2((pixel.x - pivot.x) / ppu, (height - pixel.y - pivot.y) / ppu);
            }
            obstacles.SetPath(i, path);
        }
        obstacles.enabled = true;

        // Avoid duplicate, oversized boxes; all physical furniture is represented by the pixel-mapped paths above.
        string[] blockerNames = { "Terminal BIA", "Computador desligado", "Sofá", "Janela da sala", "Mesa central" };
        foreach (string name in blockerNames)
        {
            GameObject go = GameObject.Find(name);
            BoxCollider2D box = go != null ? go.GetComponent<BoxCollider2D>() : null;
            if (box == null) continue;
            Undo.RecordObject(box, "Substituir colisão retangular");
            box.enabled = false;
        }

        // The racks have a second, generously sized footprint on their own interaction object.
        // This catches approaches from every side even if the art silhouette is taller than its base.
        GameObject serverObject = GameObject.Find("Servidores");
        if (serverObject != null)
        {
            BoxCollider2D serverBox = serverObject.GetComponent<BoxCollider2D>();
            if (serverBox == null) serverBox = Undo.AddComponent<BoxCollider2D>(serverObject);
            Undo.RecordObject(serverBox, "Corrigir colisão dos servidores");
            // A footprint is already on the background collider. A second box traps access.
            serverBox.enabled = false;
            serverBox.isTrigger = false;
            serverBox.offset = new Vector2(-0.48f, 0f);
            serverBox.size = new Vector2(1.55f, 0.62f);
        }

        GameObject serverInteraction = GameObject.Find("Servidores");
        Component serverPrompt = serverInteraction != null ? serverInteraction.GetComponent("InteracaoNarrativa") : null;
        if (serverPrompt != null)
        {
            SerializedObject serializedPrompt = new SerializedObject(serverPrompt);
            SerializedProperty reach = serializedPrompt.FindProperty("alcance");
            if (reach != null) { reach.floatValue = 2.4f; serializedPrompt.ApplyModifiedProperties(); }
        }

        EdgeCollider2D boundary = background.GetComponent<EdgeCollider2D>();
        if (boundary != null)
        {
            Undo.RecordObject(boundary, "Restaurar limite isométrico da sala");
            boundary.points = new Vector2[] { new Vector2(-7.4f, 0.5f), new Vector2(-0.2f, 2.35f), new Vector2(7.4f, 0.5f), new Vector2(7.4f, -1.5f), new Vector2(0f, -4.5f), new Vector2(-7.4f, -1.5f), new Vector2(-7.4f, 0.5f) };
        }

        // Alinha a área de interação ao vão visível na parede superior esquerda.
        GameObject exitDoor = GameObject.Find("Porta_Saida_Biblioteca");
        if (exitDoor != null)
        {
            Undo.RecordObject(exitDoor.transform, "Alinhar interação da porta de saída");
            exitDoor.transform.position = new Vector3(-5.2f, 0.8f, 0f);
            BoxCollider2D doorTrigger = exitDoor.GetComponent<BoxCollider2D>();
            if (doorTrigger != null)
            {
                Undo.RecordObject(doorTrigger, "Ajustar área de interação da porta");
                doorTrigger.size = new Vector2(1.2f, 0.8f);
                doorTrigger.isTrigger = true;
                doorTrigger.enabled = true;
            }
        }

        GameObject player = GameObject.Find("Personagem");
        CircleCollider2D feet = player != null ? player.GetComponent<CircleCollider2D>() : null;
        if (feet != null)
        {
            Undo.RecordObject(feet, "Ajustar colisão dos pés");
            feet.radius = 0.16f;
            feet.offset = new Vector2(0f, -0.36f);
        }

        Rigidbody2D body = player != null ? player.GetComponent<Rigidbody2D>() : null;
        if (body != null)
        {
            Undo.RecordObject(body, "Evitar atravessar colisores finos");
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        EditorUtility.DisplayDialog("Colisões Sala BIA", "Paredes, porta, móveis, acesso aos servidores e limite isométrico corrigidos; cena salva.", "OK");
    }
}
