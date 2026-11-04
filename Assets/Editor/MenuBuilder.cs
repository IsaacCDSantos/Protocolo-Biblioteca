using System.Collections.Generic;
using System.IO;
using ProtocoloBiblioteca.Menu;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
using UnityEngine.InputSystem.UI;
#endif

/// <summary>
/// Menu: Tools > Protocolo Biblioteca > Criar Cena do Menu Principal
/// Monta a cena Assets/Scenes/MainMenu.unity já com tudo ligado.
/// </summary>
public static class MenuBuilder
{
    // Paleta tirada do storyboard
    private static readonly Color Navy = new Color32(8, 16, 32, 235);
    private static readonly Color NavyLight = new Color32(20, 32, 58, 255);
    private static readonly Color Blue = new Color32(47, 140, 255, 255);
    private static readonly Color LightBlue = new Color32(191, 224, 255, 255);

    private static string AutoBuiltKey => "PB_MenuAutoBuilt_" + PlayerSettings.productGUID;

    // Na primeira vez que a pasta é importada no projeto, a cena é montada sozinha.
    [InitializeOnLoadMethod]
    private static void AutoBuildOnFirstImport()
    {
        EditorApplication.delayCall += () =>
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (EditorPrefs.GetBool(AutoBuiltKey, false)) return;
            if (File.Exists("Assets/Scenes/MainMenu.unity")) return;
            if (TMP_Settings.instance == null) return; // sem TMP Essentials: use o menu Tools depois de importar

            BuildScene();
        };
    }

    [MenuItem("Tools/Protocolo Biblioteca/Criar Cena do Menu Principal")]
    public static void BuildScene()
    {
        if (TMP_Settings.instance == null)
        {
            EditorUtility.DisplayDialog("TextMeshPro",
                "Importe o TMP Essentials em Window > TextMeshPro > Import TMP Essential Resources e rode de novo.",
                "OK");
            return;
        }

        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        Camera cam = Camera.main;
        if (cam != null)
        {
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color32(5, 10, 20, 255);
        }

        // ---------- Canvas + EventSystem ----------
        var canvasGO = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasGO.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasGO.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        var esGO = new GameObject("EventSystem", typeof(EventSystem));
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
        esGO.AddComponent<InputSystemUIInputModule>();
#else
        esGO.AddComponent<StandaloneInputModule>();
#endif

        Transform root = canvasGO.transform;

        // ---------- Fundo ----------
        var bg = NewUI("Background", root);
        Stretch(bg);
        var bgImg = bg.gameObject.AddComponent<Image>();
        bgImg.raycastTarget = false;
        Sprite bgSprite = FindSprite("menu_background");
        if (bgSprite != null) bgImg.sprite = bgSprite;
        else bgImg.color = new Color32(10, 18, 36, 255);

        var overlay = NewUI("Overlay", root);
        Stretch(overlay);
        var ovImg = overlay.gameObject.AddComponent<Image>();
        ovImg.color = new Color(0f, 0f, 0f, 0.5f);
        ovImg.raycastTarget = false;

        // ---------- Painel principal ----------
        var main = NewUI("MainPanel", root);
        Stretch(main);

        //var title1 = NewText("TituloPequeno", main, "PROTOCOLO:", 56, LightBlue, TextAlignmentOptions.TopLeft, FontStyles.Bold);
        //#Place(title1.rectTransform, new Vector2(0, 1), new Vector2(0, 1), new Vector2(120, -80), new Vector2(900, 80));

        //var title2 = NewText("TituloGrande", main, "BIBLIOTECA", 150, Color.white, TextAlignmentOptions.TopLeft, FontStyles.Bold);
        //Place(title2.rectTransform, new Vector2(0, 1), new Vector2(0, 1), new Vector2(112, -140), new Vector2(1200, 180));

        //var tagline = NewText("Frase", main, "22:15. A biblioteca fechou. Você ainda está aqui.", 32, Blue, TextAlignmentOptions.TopLeft, FontStyles.Italic);
        //Place(tagline.rectTransform, new Vector2(0, 1), new Vector2(0, 1), new Vector2(120, -330), new Vector2(1000, 50));

        var list = NewUI("Botoes", main);
        Place(list, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(120, -180), new Vector2(560, 500));
        var vlg = list.gameObject.AddComponent<VerticalLayoutGroup>();
        vlg.spacing = 22;
        vlg.childAlignment = TextAnchor.UpperLeft;
        vlg.childControlWidth = true;
        vlg.childControlHeight = true;
        vlg.childForceExpandWidth = true;
        vlg.childForceExpandHeight = false;

        Button btnPlay = NewButton("BtnJogar", list, "JOGAR", new Vector2(560, 100));
        Button btnSettings = NewButton("BtnConfig", list, "CONFIGURAÇÕES", new Vector2(560, 100));
        Button btnCredits = NewButton("BtnCreditos", list, "CRÉDITOS", new Vector2(560, 100));
        Button btnQuit = NewButton("BtnSair", list, "SAIR", new Vector2(560, 100));

        // Personagem (opcional): precisa do spritesheet fatiado em grade 6x3
        Sprite paulo = FindSpriteByName("paulo_sheet", "paulo_sheet_12");
        if (paulo != null)
        {
            var prt = NewUI("Paulo", main);
            Place(prt, new Vector2(1, 0), new Vector2(1, 0), new Vector2(-200, 70), new Vector2(420, 640));
            var pimg = prt.gameObject.AddComponent<Image>();
            pimg.sprite = paulo;
            pimg.preserveAspect = true;
            pimg.raycastTarget = false;
            prt.gameObject.AddComponent<IdleBob>();
        }

        // ---------- Painel de configurações ----------
        var settings = NewUI("SettingsPanel", root);
        Stretch(settings);
        var sDim = settings.gameObject.AddComponent<Image>();
        sDim.color = new Color(0f, 0f, 0f, 0.75f);

        var sBox = NewBox("Caixa", settings, new Vector2(1000, 780));
        var sTitle = NewText("Titulo", sBox, "CONFIGURAÇÕES", 64, Color.white, TextAlignmentOptions.Top, FontStyles.Bold);
        Place(sTitle.rectTransform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -40), new Vector2(900, 90));

        var content = NewUI("Conteudo", sBox);
        content.anchorMin = Vector2.zero;
        content.anchorMax = Vector2.one;
        content.offsetMin = new Vector2(70, 170);
        content.offsetMax = new Vector2(-70, -170);
        var cvlg = content.gameObject.AddComponent<VerticalLayoutGroup>();
        cvlg.spacing = 28;
        cvlg.childAlignment = TextAnchor.UpperCenter;
        cvlg.childControlWidth = true;
        cvlg.childControlHeight = true;
        cvlg.childForceExpandWidth = true;
        cvlg.childForceExpandHeight = false;

        Slider masterSlider = NewSliderRow(content, "Volume geral", out TMP_Text masterValue);
        Slider musicSlider = NewSliderRow(content, "Música", out TMP_Text musicValue);
        Toggle muteToggle = NewToggleRow(content, "Mudo");
        Toggle fullToggle = NewToggleRow(content, "Tela cheia");

        var sButtons = NewUI("Rodape", sBox);
        Place(sButtons, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 40), new Vector2(820, 80));
        var hlg = sButtons.gameObject.AddComponent<HorizontalLayoutGroup>();
        hlg.spacing = 40;
        hlg.childAlignment = TextAnchor.MiddleCenter;
        hlg.childControlWidth = true;
        hlg.childControlHeight = true;
        hlg.childForceExpandWidth = true;
        hlg.childForceExpandHeight = true;
        Button btnReset = NewButton("BtnPadrao", sButtons, "RESTAURAR PADRÃO", new Vector2(390, 80));
        Button btnBackS = NewButton("BtnVoltar", sButtons, "VOLTAR", new Vector2(390, 80));

        // ---------- Painel de créditos ----------
        var credits = NewUI("CreditsPanel", root);
        Stretch(credits);
        var cDim = credits.gameObject.AddComponent<Image>();
        cDim.color = new Color(0f, 0f, 0f, 0.75f);

        var cBox = NewBox("Caixa", credits, new Vector2(1000, 700));
        var cTitle = NewText("Titulo", cBox, "CRÉDITOS", 64, Color.white, TextAlignmentOptions.Top, FontStyles.Bold);
        Place(cTitle.rectTransform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -40), new Vector2(900, 90));
        var cText = NewText("CreditsText", cBox,
            "PROTOCOLO: BIBLIOTECA\n\nEquipe:\nDavi Martins\nIsaac Coelho\nIghor Lima\nPaulo Afonso\nDavi Lima",
            36, LightBlue, TextAlignmentOptions.Center);
        Place(cText.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 10), new Vector2(850, 420));
        var cBtns = NewUI("Rodape", cBox);
        Place(cBtns, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 40), new Vector2(400, 80));
        var chlg = cBtns.gameObject.AddComponent<HorizontalLayoutGroup>();
        chlg.childControlWidth = true;
        chlg.childControlHeight = true;
        chlg.childForceExpandWidth = true;
        chlg.childForceExpandHeight = true;
        Button btnBackC = NewButton("BtnVoltar", cBtns, "VOLTAR", new Vector2(400, 80));

        // ---------- Fade ----------
        var fade = NewUI("Fade", root);
        Stretch(fade);
        var fadeImg = fade.gameObject.AddComponent<Image>();
        fadeImg.color = Color.black;
        fadeImg.raycastTarget = true;
        var fadeGroup = fade.gameObject.AddComponent<CanvasGroup>();
        fadeGroup.alpha = 1f;
        fadeGroup.blocksRaycasts = false;

        // ---------- Áudio ----------
        var audioGO = new GameObject("MenuAudio");
        var musicSrc = audioGO.AddComponent<AudioSource>();
        musicSrc.loop = true;
        musicSrc.playOnAwake = true;
        var sfxSrc = new GameObject("SFX").AddComponent<AudioSource>();
        sfxSrc.transform.SetParent(audioGO.transform);
        sfxSrc.playOnAwake = false;

        // ---------- Scripts + ligações ----------
        var mgr = new GameObject("MenuManager");
        var controller = mgr.AddComponent<MainMenuController>();
        var settingsMenu = settings.gameObject.AddComponent<SettingsMenu>();

        var so = new SerializedObject(controller);
        so.FindProperty("mainPanel").objectReferenceValue = main.gameObject;
        so.FindProperty("settingsPanel").objectReferenceValue = settings.gameObject;
        so.FindProperty("creditsPanel").objectReferenceValue = credits.gameObject;
        so.FindProperty("firstSelected").objectReferenceValue = btnPlay.gameObject;
        so.FindProperty("musicSource").objectReferenceValue = musicSrc;
        so.FindProperty("sfxSource").objectReferenceValue = sfxSrc;
        so.FindProperty("fadeGroup").objectReferenceValue = fadeGroup;
        so.ApplyModifiedPropertiesWithoutUndo();

        var sso = new SerializedObject(settingsMenu);
        sso.FindProperty("masterSlider").objectReferenceValue = masterSlider;
        sso.FindProperty("musicSlider").objectReferenceValue = musicSlider;
        sso.FindProperty("muteToggle").objectReferenceValue = muteToggle;
        sso.FindProperty("fullscreenToggle").objectReferenceValue = fullToggle;
        sso.FindProperty("masterValueText").objectReferenceValue = masterValue;
        sso.FindProperty("musicValueText").objectReferenceValue = musicValue;
        sso.FindProperty("musicSource").objectReferenceValue = musicSrc;
        sso.ApplyModifiedPropertiesWithoutUndo();

        UnityEventTools.AddPersistentListener(btnPlay.onClick, controller.OnPlay);
        UnityEventTools.AddPersistentListener(btnSettings.onClick, controller.OnSettings);
        UnityEventTools.AddPersistentListener(btnCredits.onClick, controller.OnCredits);
        UnityEventTools.AddPersistentListener(btnQuit.onClick, controller.OnQuit);
        UnityEventTools.AddPersistentListener(btnBackS.onClick, controller.ShowMain);
        UnityEventTools.AddPersistentListener(btnBackC.onClick, controller.ShowMain);
        UnityEventTools.AddPersistentListener(btnReset.onClick, settingsMenu.ResetToDefaults);

        // Painéis secundários começam desligados
        settings.gameObject.SetActive(false);
        credits.gameObject.SetActive(false);

        // ---------- Salvar cena e registrar no Build Settings ----------
        Directory.CreateDirectory("Assets/Scenes");
        const string scenePath = "Assets/Scenes/MainMenu.unity";
        EditorSceneManager.SaveScene(scene, scenePath);

        var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        scenes.RemoveAll(s => s.path == scenePath);
        scenes.Insert(0, new EditorBuildSettingsScene(scenePath, true));
        EditorBuildSettings.scenes = scenes.ToArray();

        EditorPrefs.SetBool(AutoBuiltKey, true);

        Debug.Log("[Menu] Cena criada em " + scenePath + " e colocada como primeira do Build Settings. Aperte Play!");
    }

    // ================= Helpers de UI =================

    private static RectTransform NewUI(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return go.GetComponent<RectTransform>();
    }

    private static void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    private static void Place(RectTransform rt, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size)
    {
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.pivot = pivot;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
    }

    private static TextMeshProUGUI NewText(string name, Transform parent, string text, float size, Color color,
        TextAlignmentOptions align, FontStyles style = FontStyles.Normal)
    {
        var rt = NewUI(name, parent);
        var t = rt.gameObject.AddComponent<TextMeshProUGUI>();
        t.text = text;
        t.fontSize = size;
        t.color = color;
        t.alignment = align;
        t.fontStyle = style;
        t.raycastTarget = false;
        t.enableWordWrapping = true;
        return t;
    }

    private static RectTransform NewBox(string name, Transform parent, Vector2 size)
    {
        var rt = NewUI(name, parent);
        Place(rt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, size);
        var img = rt.gameObject.AddComponent<Image>();
        img.color = Navy;
        var ol = rt.gameObject.AddComponent<Outline>();
        ol.effectColor = Blue;
        ol.effectDistance = new Vector2(4, -4);
        return rt;
    }

    private static Button NewButton(string name, Transform parent, string label, Vector2 size)
    {
        var rt = NewUI(name, parent);
        rt.sizeDelta = size;

        var img = rt.gameObject.AddComponent<Image>();
        img.color = Navy;

        var ol = rt.gameObject.AddComponent<Outline>();
        ol.effectColor = Blue;
        ol.effectDistance = new Vector2(3, -3);

        var btn = rt.gameObject.AddComponent<Button>();
        btn.targetGraphic = img;
        var cb = btn.colors;
        cb.normalColor = Color.white;
        cb.highlightedColor = Color.white;
        cb.selectedColor = Color.white;
        cb.pressedColor = new Color(0.7f, 0.7f, 0.7f, 1f);
        cb.disabledColor = new Color(1f, 1f, 1f, 0.4f);
        btn.colors = cb;

        var le = rt.gameObject.AddComponent<LayoutElement>();
        le.preferredWidth = size.x;
        le.preferredHeight = size.y;

        var txt = NewText("Texto", rt, label, 44, Color.white, TextAlignmentOptions.Center, FontStyles.Bold);
        Stretch(txt.rectTransform);

        rt.gameObject.AddComponent<ButtonHoverFX>();
        return btn;
    }

    private static RectTransform NewRow(Transform parent, string label)
    {
        var row = NewUI("Linha_" + label, parent);
        var hlg = row.gameObject.AddComponent<HorizontalLayoutGroup>();
        hlg.spacing = 30;
        hlg.childAlignment = TextAnchor.MiddleLeft;
        hlg.childControlWidth = true;
        hlg.childControlHeight = true;
        hlg.childForceExpandWidth = false;
        hlg.childForceExpandHeight = false;

        var rowLE = row.gameObject.AddComponent<LayoutElement>();
        rowLE.preferredHeight = 70;

        var txt = NewText("Label", row, label, 40, LightBlue, TextAlignmentOptions.MidlineLeft);
        var le = txt.gameObject.AddComponent<LayoutElement>();
        le.preferredWidth = 330;
        le.preferredHeight = 60;
        return row;
    }

    private static Slider NewSliderRow(Transform parent, string label, out TMP_Text valueText)
    {
        var row = NewRow(parent, label);

        var res = new DefaultControls.Resources
        {
            standard = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd"),
            background = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Background.psd"),
            inputField = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/InputFieldBackground.psd"),
            knob = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd"),
            checkmark = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Checkmark.psd"),
            dropdown = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/DropdownArrow.psd"),
            mask = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UIMask.psd")
        };

        GameObject sliderGO = DefaultControls.CreateSlider(res);
        sliderGO.name = "Slider";
        sliderGO.transform.SetParent(row, false);

        var le = sliderGO.AddComponent<LayoutElement>();
        le.flexibleWidth = 1;
        le.preferredHeight = 44;

        var slider = sliderGO.GetComponent<Slider>();
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.value = 1f;

        var bgT = sliderGO.transform.Find("Background");
        if (bgT != null) bgT.GetComponent<Image>().color = NavyLight;
        var fillT = sliderGO.transform.Find("Fill Area/Fill");
        if (fillT != null) fillT.GetComponent<Image>().color = Blue;
        var handleT = sliderGO.transform.Find("Handle Slide Area/Handle");
        if (handleT != null)
        {
            handleT.GetComponent<Image>().color = Color.white;
            ((RectTransform)handleT).sizeDelta = new Vector2(30, 0);
        }

        var val = NewText("Valor", row, "100%", 36, Color.white, TextAlignmentOptions.MidlineRight);
        var vle = val.gameObject.AddComponent<LayoutElement>();
        vle.preferredWidth = 110;
        vle.preferredHeight = 60;
        valueText = val;

        return slider;
    }

    private static Toggle NewToggleRow(Transform parent, string label)
    {
        var row = NewRow(parent, label);

        var tr = NewUI("Toggle", row);
        var le = tr.gameObject.AddComponent<LayoutElement>();
        le.preferredWidth = 56;
        le.preferredHeight = 56;

        var bg = tr.gameObject.AddComponent<Image>();
        bg.color = NavyLight;
        var ol = tr.gameObject.AddComponent<Outline>();
        ol.effectColor = Blue;
        ol.effectDistance = new Vector2(3, -3);

        var check = NewUI("Check", tr);
        check.anchorMin = Vector2.zero;
        check.anchorMax = Vector2.one;
        check.offsetMin = new Vector2(10, 10);
        check.offsetMax = new Vector2(-10, -10);
        var checkImg = check.gameObject.AddComponent<Image>();
        checkImg.color = Blue;
        checkImg.raycastTarget = false;

        var toggle = tr.gameObject.AddComponent<Toggle>();
        toggle.targetGraphic = bg;
        toggle.graphic = checkImg;
        toggle.isOn = false;
        return toggle;
    }

    // ================= Helpers de assets =================

    private static string FindTexturePath(string nameWithoutExtension)
    {
        string[] guids = AssetDatabase.FindAssets(nameWithoutExtension + " t:Texture2D");
        foreach (string g in guids)
        {
            string p = AssetDatabase.GUIDToAssetPath(g);
            if (Path.GetFileNameWithoutExtension(p) == nameWithoutExtension) return p;
        }
        return null;
    }

    /// <summary>Acha a textura, configura como Sprite pixel-perfect e devolve o sprite.</summary>
    private static Sprite FindSprite(string textureName)
    {
        string path = FindTexturePath(textureName);
        if (path == null)
        {
            Debug.LogWarning($"[Menu] Não achei \"{textureName}\" no projeto. O fundo ficará em cor sólida. " +
                             "Coloque a imagem em Assets/Sprites com esse nome e rode o menu de novo.");
            return null;
        }

        ConfigurePixelArt(path);
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    /// <summary>Procura um sprite fatiado (ex.: paulo_sheet_12) dentro de uma textura Multiple.</summary>
    private static Sprite FindSpriteByName(string textureName, string spriteName)
    {
        string path = FindTexturePath(textureName);
        if (path == null) return null;

        ConfigurePixelArt(path);
        foreach (Object o in AssetDatabase.LoadAllAssetsAtPath(path))
        {
            if (o is Sprite s && s.name == spriteName) return s;
        }
        Debug.LogWarning($"[Menu] \"{textureName}\" não está fatiada (Sprite Mode: Multiple, grade 6x3). Personagem não adicionado.");
        return null;
    }

    private static void ConfigurePixelArt(string path)
    {
        var imp = AssetImporter.GetAtPath(path) as TextureImporter;
        if (imp == null) return;

        bool changed = false;
        if (imp.textureType != TextureImporterType.Sprite) { imp.textureType = TextureImporterType.Sprite; changed = true; }
        if (imp.filterMode != FilterMode.Point) { imp.filterMode = FilterMode.Point; changed = true; }
        if (imp.textureCompression != TextureImporterCompression.Uncompressed) { imp.textureCompression = TextureImporterCompression.Uncompressed; changed = true; }
        if (imp.mipmapEnabled) { imp.mipmapEnabled = false; changed = true; }
        if (imp.maxTextureSize < 4096) { imp.maxTextureSize = 4096; changed = true; }

        if (changed) imp.SaveAndReimport();
    }
}