using System.Collections.Generic;
using ProtocoloBiblioteca.Cenario;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Refaz as colisões da Sala Arquivo 0 e da Central Elétrica a partir das artes de fundo (1600x900 px,
/// coordenadas em pixels com origem no canto superior esquerdo).
/// - "Limites da sala": segue a base das paredes, dos armários encostados nelas, das grades e do guarda-corpo.
/// - Obstáculos: só a base de cada móvel no chão, porque o colisor do Paulo fica nos pés dele.
/// - OclusaoEstantes: quando os pés do Paulo passam para trás da base de um móvel alto, o recorte desse
///   móvel é desenhado por cima dele (o mesmo sistema do Acervo e da Área de Estudos).
/// Reproduzível: rode o menu de novo depois de ajustar os números.
/// </summary>
public static class ColisoesArquivo0EEletrica
{
    private static Vector2 P(float x, float y) => new Vector2(x, y);

    private sealed class Obstaculo
    {
        public string nome;
        public Vector2[] base_;
        public Obstaculo(string nome, params Vector2[] base_) { this.nome = nome; this.base_ = base_; }
    }

    private sealed class Recorte
    {
        public Vector2 inicioDaBase, fimDaBase;
        public Vector2[] silhueta; // polígono convexo
        public Recorte(Vector2 inicio, Vector2 fim, params Vector2[] silhueta) { inicioDaBase = inicio; fimDaBase = fim; this.silhueta = silhueta; }
    }

    private sealed class Sala
    {
        public string cena, fundo;
        public Vector2[] limite;
        public Obstaculo[] obstaculos;
        public Recorte[] recortes;
        public Vector2[][] esconderAtras; // linhas de trás das estantes mais altas que o Paulo
    }

    // ------------------------------------------------------------------ Sala Arquivo 0

    private static readonly Sala Arquivo0 = new Sala
    {
        cena = "Assets/Scenes/SalaArquivo0.unity",
        fundo = "SalaArquivo0_Fundo",
        // Janela e banco, estante encostada, porta central, abertura do Arquivo Zero, arquivos da direita, guarda-corpo.
        limite = new[]
        {
            P(0, 415), P(370, 352), P(378, 372), P(415, 378), P(548, 332), P(595, 305), P(640, 292), P(675, 272),
            P(795, 242), P(805, 248), P(868, 270), P(912, 281), P(1180, 361), P(1290, 398), P(1288, 447), P(1440, 505),
            P(1600, 528), P(1597, 631), P(1208, 801), P(994, 894), P(703, 894), P(599, 851), P(419, 758), P(221, 642),
            P(24, 489), P(0, 470), P(0, 415)
        },
        obstaculos = new[]
        {
            new Obstaculo("Planta esquerda", P(46, 440), P(85, 423), P(120, 438), P(117, 472), P(82, 488), P(48, 472)),
            // O banco vai até a parede: não há passagem atrás dele.
            new Obstaculo("Banco", P(196, 398), P(224, 427), P(354, 388), P(352, 350), P(196, 375)),
            // As duas fileiras encostadas: frente (327–632) e fundo (427–775).
            new Obstaculo("Estantes centrais", P(327, 650), P(580, 780), P(632, 762), P(720, 740), P(775, 722), P(477, 572), P(427, 590), P(377, 632)),
            new Obstaculo("Carrinho de caixas", P(738, 740), P(790, 773), P(850, 748), P(800, 720)),
            // A parte de trás vai além da base real, para o Paulo não encostar a ponto de sumir atrás do monitor.
            new Obstaculo("Mesa central", P(668, 430), P(668, 488), P(726, 509), P(797, 537), P(845, 535), P(1002, 486), P(1043, 478),
                P(1043, 400), P(1000, 398), P(900, 408), P(760, 420)),
            new Obstaculo("Cadeira da mesa central", P(858, 510), P(895, 500), P(930, 512), P(905, 527), P(865, 525)),
            new Obstaculo("Mesa direita", P(1013, 665), P(1013, 714), P(1097, 745), P(1195, 737), P(1312, 678), P(1318, 600), P(1200, 622), P(1100, 645)),
            new Obstaculo("Cadeira da mesa direita", P(1198, 700), P(1230, 688), P(1265, 700), P(1240, 718), P(1205, 714)),
            // Os arquivos já ficam fora do limite da sala; o colisor só reforça a frente deles.
            new Obstaculo("Arquivos e estantes da direita", P(1288, 447), P(1440, 505), P(1600, 528), P(1600, 470), P(1290, 400)),
            // A planta vai até a estante atrás dela, sem fresta para o Paulo entrar.
            new Obstaculo("Planta direita", P(1500, 528), P(1600, 528), P(1600, 612), P(1548, 630), P(1503, 612)),
        },
        recortes = new[]
        {
            new Recorte(P(327, 650), P(580, 780), P(322, 505), P(372, 483), P(640, 620), P(640, 765), P(582, 785), P(322, 655)),      // estante da frente
            new Recorte(P(427, 590), P(720, 740), P(422, 452), P(477, 428), P(785, 585), P(785, 725), P(722, 745), P(422, 595)),      // estante do fundo
            new Recorte(P(668, 488), P(1043, 478), P(662, 391), P(1012, 387), P(1045, 396), P(1045, 480), P(797, 545), P(662, 492)),  // mesa central
            // Monitor, caixa e luminária em peças separadas, para não recortar a parede vazia entre eles.
            new Recorte(P(668, 488), P(1043, 478), P(799, 340), P(867, 321), P(869, 385), P(801, 393)),                             // monitor
            new Recorte(P(668, 488), P(1043, 478), P(870, 341), P(897, 336), P(926, 347), P(926, 380), P(871, 372)),                // caixa
            new Recorte(P(668, 488), P(1043, 478), P(933, 320), P(955, 318), P(968, 345), P(966, 393), P(940, 393)),                // luminária
            new Recorte(P(1013, 714), P(1318, 650), P(1008, 621), P(1320, 564), P(1323, 662), P(1097, 748), P(1010, 717)),             // mesa direita
            new Recorte(P(1013, 714), P(1318, 650), P(1164, 543), P(1214, 526), P(1216, 575), P(1205, 590), P(1166, 586)),             // monitor
            new Recorte(P(1013, 714), P(1318, 650), P(1217, 522), P(1253, 515), P(1297, 540), P(1297, 580), P(1240, 586), P(1217, 560)), // tela de trás e impressora
            new Recorte(P(738, 740), P(850, 748), P(737, 650), P(797, 628), P(852, 668), P(852, 765), P(790, 780), P(737, 752)),       // carrinho
        },
        // As estantes centrais são mais altas que o Paulo: logo atrás delas ele some (EsconderAtrasDeEstantes).
        esconderAtras = new[]
        {
            // As pontas passam 15 px além da estante: o Paulo (≈70 px de largura) some enquanto a maior parte dele está atrás.
            new[] { P(312, 655), P(377, 632), P(477, 572), P(790, 730) },
        }
    };

    // ------------------------------------------------------------------ Central Elétrica

    private static readonly Sala CentralEletrica = new Sala
    {
        cena = "Assets/Scenes/CentralEletrica.unity",
        fundo = "CentralEletrica_Fundo",
        // Planta e armário pequeno, armários altos, extintor, porta do Arquivo 0, armários do fundo, grade, guarda-corpo.
        limite = new[]
        {
            P(117, 483), P(276, 465), P(330, 467), P(427, 442), P(478, 420), P(478, 378), P(560, 348), P(671, 300),
            P(819, 300), P(835, 330), P(1015, 390), P(1092, 362), P(1112, 378), P(1134, 392), P(1137, 470), P(1490, 585),
            P(1600, 600), P(1597, 806), P(1426, 878), P(1372, 894), P(769, 894), P(616, 817), P(364, 681), P(134, 549),
            P(117, 483)
        },
        obstaculos = new[]
        {
            // A parte de trás vai além da base real, para o Paulo não encostar a ponto de sumir atrás dos monitores.
            new Obstaculo("Bancada de controle", P(568, 430), P(568, 470), P(572, 495), P(945, 625), P(1045, 590), P(1042, 528), P(640, 418)),
            new Obstaculo("Cadeira da bancada", P(712, 565), P(750, 552), P(790, 565), P(760, 582), P(718, 578)),
            new Obstaculo("Caixa e carrinho de ferramentas", P(300, 650), P(428, 698), P(557, 752), P(610, 737), P(482, 660), P(375, 625)),
            new Obstaculo("Caixas inferiores", P(628, 840), P(700, 812), P(790, 830), P(862, 858), P(862, 900), P(740, 900), P(650, 870)),
            // Transformador com a plataforma listrada, até a grade: não dá para andar atrás nem em cima dele.
            new Obstaculo("Transformador direito", P(1163, 722), P(1300, 672), P(1360, 610), P(1490, 585), P(1600, 600), P(1600, 804),
                P(1440, 868), P(1172, 752)),
        },
        recortes = new[]
        {
            new Recorte(P(570, 493), P(1045, 588), P(563, 400), P(1047, 465), P(1047, 592), P(945, 628), P(565, 497)),               // bancada
            // Um recorte por monitor, para não cobrir a parede entre eles e acima deles.
            new Recorte(P(570, 493), P(1045, 588), P(639, 371), P(668, 372), P(668, 398), P(640, 397)),                             // monitor pequeno
            new Recorte(P(570, 493), P(1045, 588), P(680, 331), P(757, 333), P(757, 410), P(682, 410)),                             // monitor grande
            new Recorte(P(570, 493), P(1045, 588), P(763, 348), P(857, 358), P(858, 445), P(800, 440), P(764, 418)),                // monitor duplo
            new Recorte(P(570, 493), P(1045, 588), P(868, 384), P(928, 393), P(930, 463), P(870, 452)),                             // monitor verde
            new Recorte(P(570, 493), P(1045, 588), P(928, 407), P(961, 415), P(962, 480), P(930, 472)),                             // monitor da ponta
            new Recorte(P(300, 650), P(402, 688), P(295, 525), P(365, 500), P(485, 550), P(485, 665), P(402, 692), P(295, 655)),    // caixa grande
            new Recorte(P(428, 697), P(557, 752), P(425, 598), P(495, 570), P(615, 620), P(615, 742), P(557, 755), P(425, 700)),    // carrinho
            new Recorte(P(628, 850), P(862, 880), P(625, 775), P(690, 760), P(785, 768), P(862, 800), P(862, 900), P(625, 900)),    // caixas de baixo
        }
    };

    [MenuItem("Tools/Protocolo Biblioteca/Colisões/Ajustar Sala Arquivo 0 e salvar")]
    public static void AjustarArquivo0() => Aplicar(Arquivo0);

    [MenuItem("Tools/Protocolo Biblioteca/Colisões/Ajustar Central Elétrica e salvar")]
    public static void AjustarCentralEletrica() => Aplicar(CentralEletrica);

    // ------------------------------------------------------------------ aplicação

    private static void Aplicar(Sala sala)
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            throw new System.InvalidOperationException("Pare o jogo antes de ajustar as colisões.");
        Scene cena = SceneManager.GetActiveScene();
        if (cena.path != sala.cena)
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            cena = EditorSceneManager.OpenScene(sala.cena);
        }

        SpriteRenderer fundo = GameObject.Find(sala.fundo).GetComponent<SpriteRenderer>();
        Sprite sprite = fundo.sprite;
        const string acao = "Ajustar colisões";

        EdgeCollider2D limites = GameObject.Find("Limites da sala").GetComponent<EdgeCollider2D>();
        Undo.RecordObject(limites, acao);
        limites.points = Converter(sala.limite, fundo.transform, sprite, limites.transform);

        Transform pai = GameObject.Find("Obstaculos").transform;
        foreach (Obstaculo o in sala.obstaculos)
        {
            Transform t = pai.Find(o.nome);
            if (t == null)
            {
                t = new GameObject(o.nome).transform;
                Undo.RegisterCreatedObjectUndo(t.gameObject, acao);
                t.SetParent(pai, false);
            }
            PolygonCollider2D poligono = t.GetComponent<PolygonCollider2D>();
            if (poligono == null) poligono = Undo.AddComponent<PolygonCollider2D>(t.gameObject);
            Undo.RecordObject(poligono, acao);
            poligono.pathCount = 1;
            poligono.SetPath(0, Converter(o.base_, fundo.transform, sprite, t));
        }

        OclusaoEstantes oclusao = fundo.GetComponent<OclusaoEstantes>();
        if (oclusao == null) oclusao = Undo.AddComponent<OclusaoEstantes>(fundo.gameObject);
        SerializedObject so = new SerializedObject(oclusao);
        so.FindProperty("pesDoPaulo").objectReferenceValue = GameObject.Find("Personagem").GetComponent<CircleCollider2D>();
        SerializedProperty lista = so.FindProperty("estantes");
        lista.arraySize = sala.recortes.Length;
        for (int i = 0; i < sala.recortes.Length; i++)
        {
            SerializedProperty item = lista.GetArrayElementAtIndex(i);
            SerializedProperty silhueta = item.FindPropertyRelative("silhueta");
            silhueta.arraySize = sala.recortes[i].silhueta.Length;
            for (int j = 0; j < sala.recortes[i].silhueta.Length; j++)
                silhueta.GetArrayElementAtIndex(j).vector2Value = sala.recortes[i].silhueta[j];
            item.FindPropertyRelative("inicioDaBase").vector2Value = sala.recortes[i].inicioDaBase;
            item.FindPropertyRelative("fimDaBase").vector2Value = sala.recortes[i].fimDaBase;
        }
        so.ApplyModifiedProperties();

        if (sala.esconderAtras != null && sala.esconderAtras.Length > 0)
        {
            EsconderAtrasDeEstantes esconder = fundo.GetComponent<EsconderAtrasDeEstantes>();
            if (esconder == null) esconder = Undo.AddComponent<EsconderAtrasDeEstantes>(fundo.gameObject);
            SerializedObject se = new SerializedObject(esconder);
            se.FindProperty("pesDoPaulo").objectReferenceValue = GameObject.Find("Personagem").GetComponent<CircleCollider2D>();
            SerializedProperty zonas = se.FindProperty("zonas");
            zonas.arraySize = sala.esconderAtras.Length;
            for (int i = 0; i < sala.esconderAtras.Length; i++)
            {
                SerializedProperty zona = zonas.GetArrayElementAtIndex(i);
                // Itens criados pelo SerializedProperty não recebem os valores iniciais da classe: grava-os aqui.
                zona.FindPropertyRelative("escondidoAte").floatValue = 40f;
                zona.FindPropertyRelative("visivelApos").floatValue = 100f;
                zona.FindPropertyRelative("margemLateral").floatValue = 30f;
                SerializedProperty linha = zona.FindPropertyRelative("traseira");
                linha.arraySize = sala.esconderAtras[i].Length;
                for (int j = 0; j < sala.esconderAtras[i].Length; j++)
                    linha.GetArrayElementAtIndex(j).vector2Value = sala.esconderAtras[i][j];
            }
            se.ApplyModifiedProperties();
        }

        EditorSceneManager.MarkSceneDirty(cena);
        EditorSceneManager.SaveScene(cena);
        Debug.Log("[Colisões] " + cena.name + ": limites, obstáculos e oclusão ajustados.");
    }

    /// <summary>Pixels da arte (origem no canto superior esquerdo) para coordenadas locais de "destino".</summary>
    private static Vector2[] Converter(IList<Vector2> pixels, Transform fundo, Sprite sprite, Transform destino)
    {
        Vector2[] saida = new Vector2[pixels.Count];
        for (int i = 0; i < pixels.Count; i++)
        {
            Vector2 local = new Vector2((pixels[i].x - sprite.pivot.x) / sprite.pixelsPerUnit,
                                        (sprite.rect.height - pixels[i].y - sprite.pivot.y) / sprite.pixelsPerUnit);
            saida[i] = destino.InverseTransformPoint(fundo.TransformPoint(local));
        }
        return saida;
    }
}
