using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Runs all generators and constructs Splash, MainMenu, and Game scenes plus Build Settings order.
/// </summary>
public static class SceneBuilder
{
    private const string SceneDir = "Assets/Scenes";

    [MenuItem("Tools/Crystal Catcher/Build Everything (Assets, Prefabs, Scenes)")]
    public static void BuildAll()
    {
        UIAssetGenerator.Generate();
        AudioGenerator.Generate();
        FontAssetGenerator.Generate();
        UIPrefabBuilder.Build();

        Directory.CreateDirectory(SceneDir);

        BuildSplashScene();
        BuildMainMenuScene();
        BuildGameScene();

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene("Assets/Scenes/Splash.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/MainMenu.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/Game.unity", true)
        };

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[SceneBuilder] Done building all scenes and build settings.");
    }

    private static void SetupCommonSceneBase(out Canvas mainCanvas)
    {
        // MainCamera
        GameObject camObj = new GameObject("MainCamera");
        camObj.tag = "MainCamera";
        Camera cam = camObj.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 5f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = UIPrefabBuilder.NightIndigo;
        camObj.AddComponent<AudioListener>();

        // EventSystem
        GameObject esObj = new GameObject("EventSystem");
        esObj.AddComponent<EventSystem>();
        esObj.AddComponent<StandaloneInputModule>();

        // AudioManager
        CreateAudioManager();

        // Main Canvas
        GameObject canvasObj = new GameObject("Canvas");
        mainCanvas = canvasObj.AddComponent<Canvas>();
        mainCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;
        canvasObj.AddComponent<GraphicRaycaster>();

        // Fader Canvas
        CreateScreenFader();
    }

    private static void CreateAudioManager()
    {
        GameObject obj = new GameObject("AudioManager");
        AudioManager mgr = obj.AddComponent<AudioManager>();

        AudioSource musicSource = obj.AddComponent<AudioSource>();
        musicSource.loop = true;
        musicSource.playOnAwake = true;
        musicSource.volume = 0.45f;

        AudioSource sfxSource = obj.AddComponent<AudioSource>();
        sfxSource.loop = false;
        sfxSource.playOnAwake = false;

        UIPrefabBuilder.SetRef(mgr, "musicSource", musicSource);
        UIPrefabBuilder.SetRef(mgr, "sfxSource", sfxSource);
        UIPrefabBuilder.SetRef(mgr, "clickClip", AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SFX_Click.wav"));
        UIPrefabBuilder.SetRef(mgr, "collectClip", AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SFX_Collect.wav"));
        UIPrefabBuilder.SetRef(mgr, "hitClip", AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SFX_Hit.wav"));
        UIPrefabBuilder.SetRef(mgr, "winClip", AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SFX_Win.wav"));
        UIPrefabBuilder.SetRef(mgr, "loseClip", AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SFX_Lose.wav"));
        UIPrefabBuilder.SetRef(mgr, "countdownClip", AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SFX_Countdown.wav"));
        UIPrefabBuilder.SetRef(mgr, "musicLoopClip", AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Music_Loop.wav"));
    }

    private static void CreateScreenFader()
    {
        GameObject faderCanvasObj = new GameObject("FaderCanvas");
        Canvas faderCanvas = faderCanvasObj.AddComponent<Canvas>();
        faderCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        faderCanvas.sortingOrder = 100;
        faderCanvasObj.AddComponent<GraphicRaycaster>();

        RectTransform faderRt = UIPrefabBuilder.CreateUIObject("ScreenFader", faderCanvasObj.transform);
        UIPrefabBuilder.StretchRect(faderRt);

        Image blackImg = faderRt.gameObject.AddComponent<Image>();
        blackImg.sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/UI_Bar_Fill.png");
        blackImg.color = Color.black;
        blackImg.raycastTarget = true;

        CanvasGroup cg = faderRt.gameObject.AddComponent<CanvasGroup>();
        cg.alpha = 0f;
        cg.blocksRaycasts = false;
        faderRt.gameObject.AddComponent<ScreenFader>();
    }

    private static void CreateBackground(Transform canvasTransform, float dimAlpha)
    {
        Sprite bgSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/UI_Background_Valley.png");
        Sprite fillSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/UI_Bar_Fill.png");

        Image bg = UIPrefabBuilder.CreateUIImage("Background", canvasTransform, bgSprite, Color.white);
        UIPrefabBuilder.StretchRect(bg.rectTransform);
        bg.preserveAspect = false;

        Color dimColor = UIPrefabBuilder.NightIndigo;
        dimColor.a = dimAlpha;
        Image dim = UIPrefabBuilder.CreateUIImage("DimOverlay", canvasTransform, fillSprite, dimColor);
        UIPrefabBuilder.StretchRect(dim.rectTransform);
    }

    private static void BuildSplashScene()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        SetupCommonSceneBase(out Canvas canvas);
        CreateBackground(canvas.transform, 0.55f);

        TMP_FontAsset lilita = UIPrefabBuilder.LoadFont("Assets/Fonts/LilitaOne_SDF.asset");
        TMP_FontAsset nunito = UIPrefabBuilder.LoadFont("Assets/Fonts/Nunito_SDF.asset");
        Sprite panelSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/UI_Panel_Rounded.png");
        Sprite fillSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/UI_Bar_Fill.png");
        Sprite crystalSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/UI_Icon_Crystal.png");

        // Logo Group
        RectTransform logoGroup = UIPrefabBuilder.CreateUIObject("LogoGroup", canvas.transform);
        logoGroup.sizeDelta = new Vector2(1400f, 220f);
        logoGroup.anchoredPosition = new Vector2(0f, 90f);

        TextMeshProUGUI logoText = UIPrefabBuilder.CreateTMPText("LogoText", logoGroup, "CRYSTAL CATCHER", lilita, 140f, UIPrefabBuilder.StarGold);
        logoText.rectTransform.sizeDelta = new Vector2(1200f, 180f);
        Outline logoOutline = logoText.gameObject.AddComponent<Outline>();
        logoOutline.effectColor = UIPrefabBuilder.DeepIndigo;
        logoOutline.effectDistance = new Vector2(5f, -5f);

        Image leftCrystal = UIPrefabBuilder.CreateUIImage("LeftCrystalIcon", logoGroup, crystalSprite, Color.white);
        leftCrystal.rectTransform.sizeDelta = new Vector2(100f, 100f);
        leftCrystal.rectTransform.anchoredPosition = new Vector2(-630f, 0f);
        leftCrystal.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 14f);

        Image rightCrystal = UIPrefabBuilder.CreateUIImage("RightCrystalIcon", logoGroup, crystalSprite, Color.white);
        rightCrystal.rectTransform.sizeDelta = new Vector2(100f, 100f);
        rightCrystal.rectTransform.anchoredPosition = new Vector2(630f, 0f);
        rightCrystal.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -14f);

        // Loading Bar
        RectTransform loadingBar = UIPrefabBuilder.CreateUIObject("LoadingBar", canvas.transform);
        loadingBar.sizeDelta = new Vector2(800f, 44f);
        loadingBar.anchoredPosition = new Vector2(0f, -190f);

        Image barBg = UIPrefabBuilder.CreateUIImage("BarBackground", loadingBar, panelSprite, UIPrefabBuilder.DeepIndigo, Image.Type.Sliced);
        UIPrefabBuilder.StretchRect(barBg.rectTransform);
        Outline barOutline = barBg.gameObject.AddComponent<Outline>();
        barOutline.effectColor = UIPrefabBuilder.CrystalPurple;
        barOutline.effectDistance = new Vector2(2f, -2f);

        Image barMaskImg = UIPrefabBuilder.CreateUIImage("BarMask", loadingBar, panelSprite, Color.white, Image.Type.Sliced);
        UIPrefabBuilder.StretchRect(barMaskImg.rectTransform, 5f);
        Mask barMask = barMaskImg.gameObject.AddComponent<Mask>();
        barMask.showMaskGraphic = false;

        Image barFill = UIPrefabBuilder.CreateUIImage("BarFill", barMaskImg.transform, fillSprite, UIPrefabBuilder.StarGold, Image.Type.Filled);
        UIPrefabBuilder.StretchRect(barFill.rectTransform, 0f);
        barFill.fillMethod = Image.FillMethod.Horizontal;
        barFill.fillOrigin = (int)Image.OriginHorizontal.Left;
        barFill.fillAmount = 0f;

        TextMeshProUGUI loadingText = UIPrefabBuilder.CreateTMPText("LoadingText", canvas.transform, "Loading 0%", nunito, 36f, UIPrefabBuilder.MoonWhite);
        loadingText.rectTransform.sizeDelta = new Vector2(500f, 60f);
        loadingText.rectTransform.anchoredPosition = new Vector2(0f, -255f);

        GameObject ctrlObj = new GameObject("SplashController");
        SplashScreen splash = ctrlObj.AddComponent<SplashScreen>();
        UIPrefabBuilder.SetRef(splash, "barFill", barFill);
        UIPrefabBuilder.SetRef(splash, "percentText", loadingText);
        UIPrefabBuilder.SetRef(splash, "logo", logoGroup);
        UIPrefabBuilder.SetRef(splash, "loadingBar", loadingBar);

        ValidateSceneNaming(scene);
        EditorSceneManager.SaveScene(scene, Path.Combine(SceneDir, "Splash.unity").Replace("\\", "/"));
    }

    private static void BuildMainMenuScene()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        SetupCommonSceneBase(out Canvas canvas);
        CreateBackground(canvas.transform, 0.35f);

        TMP_FontAsset lilita = UIPrefabBuilder.LoadFont("Assets/Fonts/LilitaOne_SDF.asset");
        TMP_FontAsset nunito = UIPrefabBuilder.LoadFont("Assets/Fonts/Nunito_SDF.asset");
        Sprite crystalSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/UI_Icon_Crystal.png");
        GameObject styledButtonPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/StyledButton.prefab");
        GameObject settingsPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/SettingsPanel.prefab");

        // Title Group anchored top
        RectTransform titleGroup = UIPrefabBuilder.CreateUIObject("TitleGroup", canvas.transform);
        titleGroup.anchorMin = new Vector2(0.5f, 1f);
        titleGroup.anchorMax = new Vector2(0.5f, 1f);
        titleGroup.sizeDelta = new Vector2(1450f, 220f);
        titleGroup.anchoredPosition = new Vector2(0f, -190f);
        titleGroup.gameObject.AddComponent<TitleBreathe>();

        TextMeshProUGUI titleText = UIPrefabBuilder.CreateTMPText("TitleText", titleGroup, "CRYSTAL CATCHER", lilita, 150f, UIPrefabBuilder.StarGold);
        titleText.rectTransform.sizeDelta = new Vector2(1260f, 190f);
        Outline titleOutline = titleText.gameObject.AddComponent<Outline>();
        titleOutline.effectColor = UIPrefabBuilder.DeepIndigo;
        titleOutline.effectDistance = new Vector2(5f, -5f);

        Image leftCrystal = UIPrefabBuilder.CreateUIImage("TitleLeftCrystal", titleGroup, crystalSprite, Color.white);
        leftCrystal.rectTransform.sizeDelta = new Vector2(105f, 105f);
        leftCrystal.rectTransform.anchoredPosition = new Vector2(-660f, 0f);
        leftCrystal.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 15f);

        Image rightCrystal = UIPrefabBuilder.CreateUIImage("TitleRightCrystal", titleGroup, crystalSprite, Color.white);
        rightCrystal.rectTransform.sizeDelta = new Vector2(105f, 105f);
        rightCrystal.rectTransform.anchoredPosition = new Vector2(660f, 0f);
        rightCrystal.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -15f);

        GameObject ctrlObj = new GameObject("MainMenuController");
        MainMenu menu = ctrlObj.AddComponent<MainMenu>();

        // 1000-Level Selector Group
        RectTransform levelSelectorGroup = UIPrefabBuilder.CreateUIObject("LevelSelectorGroup", canvas.transform);
        levelSelectorGroup.anchorMin = new Vector2(0.5f, 1f);
        levelSelectorGroup.anchorMax = new Vector2(0.5f, 1f);
        levelSelectorGroup.sizeDelta = new Vector2(820f, 84f);
        levelSelectorGroup.anchoredPosition = new Vector2(0f, -345f);

        GameObject prevJumpObj = CreateSmallSelectorButton(styledButtonPrefab, levelSelectorGroup, "PrevJumpButton", "<<", new Vector2(92f, 74f), new Vector2(-340f, 0f), 34f);
        UnityEventTools.AddPersistentListener(prevJumpObj.GetComponent<Button>().onClick, menu.OnPrevJumpClicked);

        GameObject prevLvObj = CreateSmallSelectorButton(styledButtonPrefab, levelSelectorGroup, "PrevLevelButton", "<", new Vector2(82f, 74f), new Vector2(-238f, 0f), 40f);
        UnityEventTools.AddPersistentListener(prevLvObj.GetComponent<Button>().onClick, menu.OnPrevLevelClicked);

        TextMeshProUGUI levelTitleText = UIPrefabBuilder.CreateTMPText("LevelTitleText", levelSelectorGroup, "LEVEL 1 / 1000", lilita, 46f, UIPrefabBuilder.StarGold);
        levelTitleText.rectTransform.sizeDelta = new Vector2(370f, 74f);
        Outline lvOutline = levelTitleText.gameObject.AddComponent<Outline>();
        lvOutline.effectColor = UIPrefabBuilder.DeepIndigo;
        lvOutline.effectDistance = new Vector2(3f, -3f);

        GameObject nextLvObj = CreateSmallSelectorButton(styledButtonPrefab, levelSelectorGroup, "NextLevelButton", ">", new Vector2(82f, 74f), new Vector2(238f, 0f), 40f);
        UnityEventTools.AddPersistentListener(nextLvObj.GetComponent<Button>().onClick, menu.OnNextLevelClicked);

        GameObject nextJumpObj = CreateSmallSelectorButton(styledButtonPrefab, levelSelectorGroup, "NextJumpButton", ">>", new Vector2(92f, 74f), new Vector2(340f, 0f), 34f);
        UnityEventTools.AddPersistentListener(nextJumpObj.GetComponent<Button>().onClick, menu.OnNextJumpClicked);

        // Goal & Best Score
        TextMeshProUGUI bestText = UIPrefabBuilder.CreateTMPText("BestScoreText", canvas.transform, "Goal: 8 Crystals (45s)  ·  Best: 0", nunito, 32f, UIPrefabBuilder.MoonWhite);
        bestText.rectTransform.anchorMin = new Vector2(0.5f, 1f);
        bestText.rectTransform.anchorMax = new Vector2(0.5f, 1f);
        bestText.rectTransform.sizeDelta = new Vector2(860f, 50f);
        bestText.rectTransform.anchoredPosition = new Vector2(0f, -420f);

        // Button Group
        RectTransform buttonGroup = UIPrefabBuilder.CreateUIObject("ButtonGroup", canvas.transform);
        buttonGroup.sizeDelta = new Vector2(560f, 410f);
        buttonGroup.anchoredPosition = new Vector2(0f, -175f);

        GameObject playObj = (GameObject)PrefabUtility.InstantiatePrefab(styledButtonPrefab, buttonGroup);
        playObj.name = "PlayButton";
        UIPrefabBuilder.ConfigureButtonInstance(playObj, "PLAY", UIPrefabBuilder.StarGold, UIPrefabBuilder.NightIndigo, new Vector2(520f, 112f));
        playObj.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 138f);
        UnityEventTools.AddPersistentListener(playObj.GetComponent<Button>().onClick, menu.OnPlayClicked);

        GameObject settingsBtnObj = (GameObject)PrefabUtility.InstantiatePrefab(styledButtonPrefab, buttonGroup);
        settingsBtnObj.name = "SettingsButton";
        UIPrefabBuilder.ConfigureButtonInstance(settingsBtnObj, "SETTINGS", UIPrefabBuilder.CrystalPurple, UIPrefabBuilder.MoonWhite, new Vector2(520f, 112f));
        settingsBtnObj.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 0f);
        UnityEventTools.AddPersistentListener(settingsBtnObj.GetComponent<Button>().onClick, menu.OnSettingsClicked);

        GameObject quitObj = (GameObject)PrefabUtility.InstantiatePrefab(styledButtonPrefab, buttonGroup);
        quitObj.name = "QuitButton";
        UIPrefabBuilder.ConfigureButtonInstance(quitObj, "QUIT", UIPrefabBuilder.OrbPink, UIPrefabBuilder.MoonWhite, new Vector2(520f, 112f));
        quitObj.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -138f);
        UnityEventTools.AddPersistentListener(quitObj.GetComponent<Button>().onClick, menu.OnQuitClicked);

        // Footer
        Color footerCol = UIPrefabBuilder.MoonWhite;
        footerCol.a = 0.7f;
        TextMeshProUGUI footer = UIPrefabBuilder.CreateTMPText("FooterText", canvas.transform, "v0.2 · 1000 Levels · Kerem Acar", nunito, 28f, footerCol, TextAlignmentOptions.BottomLeft);
        footer.rectTransform.anchorMin = new Vector2(0f, 0f);
        footer.rectTransform.anchorMax = new Vector2(0f, 0f);
        footer.rectTransform.pivot = new Vector2(0f, 0f);
        footer.rectTransform.sizeDelta = new Vector2(560f, 50f);
        footer.rectTransform.anchoredPosition = new Vector2(36f, 24f);

        // Settings Panel Instance
        GameObject settingsInstance = (GameObject)PrefabUtility.InstantiatePrefab(settingsPrefab, canvas.transform);
        settingsInstance.name = "SettingsPanel";
        settingsInstance.SetActive(false);

        // Wire MainMenu references
        SerializedObject menuSo = new SerializedObject(menu);
        SerializedProperty btnsProp = menuSo.FindProperty("menuButtons");
        btnsProp.arraySize = 3;
        btnsProp.GetArrayElementAtIndex(0).objectReferenceValue = playObj.GetComponent<RectTransform>();
        btnsProp.GetArrayElementAtIndex(1).objectReferenceValue = settingsBtnObj.GetComponent<RectTransform>();
        btnsProp.GetArrayElementAtIndex(2).objectReferenceValue = quitObj.GetComponent<RectTransform>();
        menuSo.FindProperty("settingsPanel").objectReferenceValue = settingsInstance.GetComponent<PanelAnimator>();
        menuSo.FindProperty("bestScoreText").objectReferenceValue = bestText;
        menuSo.FindProperty("levelTitleText").objectReferenceValue = levelTitleText;
        menuSo.ApplyModifiedPropertiesWithoutUndo();

        ValidateSceneNaming(scene);
        EditorSceneManager.SaveScene(scene, Path.Combine(SceneDir, "MainMenu.unity").Replace("\\", "/"));
    }

    private static void BuildGameScene()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        SetupCommonSceneBase(out Canvas canvas);
        CreateBackground(canvas.transform, 0.15f);

        TMP_FontAsset lilita = UIPrefabBuilder.LoadFont("Assets/Fonts/LilitaOne_SDF.asset");
        TMP_FontAsset nunito = UIPrefabBuilder.LoadFont("Assets/Fonts/Nunito_SDF.asset");
        Sprite fillSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/UI_Bar_Fill.png");
        Sprite panelSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/UI_Panel_Rounded.png");
        Sprite heartSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/UI_Icon_Heart.png");
        Sprite crystalSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/UI_Icon_Crystal.png");
        Sprite pauseSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/UI_Icon_Pause.png");
        Sprite catcherSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/UI_Player_Catcher.png");

        GameObject styledButtonPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/StyledButton.prefab");
        GameObject settingsPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/SettingsPanel.prefab");
        FallingItem crystalPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Crystal.prefab").GetComponent<FallingItem>();
        FallingItem orbPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/ShadowOrb.prefab").GetComponent<FallingItem>();

        GameObject ctrlObj = new GameObject("GameController");
        GameManager gameManager = ctrlObj.AddComponent<GameManager>();
        PauseMenu pauseMenu = ctrlObj.AddComponent<PauseMenu>();

        // GameArea
        RectTransform gameArea = UIPrefabBuilder.CreateUIObject("GameArea", canvas.transform);
        UIPrefabBuilder.StretchRect(gameArea);
        ItemSpawner spawner = gameArea.gameObject.AddComponent<ItemSpawner>();

        Image playerImg = UIPrefabBuilder.CreateUIImage("Player", gameArea, catcherSprite, Color.white);
        playerImg.rectTransform.anchorMin = new Vector2(0.5f, 0f);
        playerImg.rectTransform.anchorMax = new Vector2(0.5f, 0f);
        playerImg.rectTransform.sizeDelta = new Vector2(220f, 80f);
        playerImg.rectTransform.anchoredPosition = new Vector2(0f, 225f);
        PlayerController player = playerImg.gameObject.AddComponent<PlayerController>();
        UIPrefabBuilder.SetRef(player, "gameArea", gameArea);
        UIPrefabBuilder.SetRef(player, "gameManager", gameManager);

        UIPrefabBuilder.SetRef(spawner, "crystalPrefab", crystalPrefab);
        UIPrefabBuilder.SetRef(spawner, "orbPrefab", orbPrefab);
        UIPrefabBuilder.SetRef(spawner, "spawnParent", gameArea);
        UIPrefabBuilder.SetRef(spawner, "playerController", player);
        UIPrefabBuilder.SetRef(spawner, "gameManager", gameManager);

        // HUD
        RectTransform hudRt = UIPrefabBuilder.CreateUIObject("HUD", canvas.transform);
        UIPrefabBuilder.StretchRect(hudRt);
        HUDController hud = hudRt.gameObject.AddComponent<HUDController>();

        Color topBarCol = UIPrefabBuilder.NightIndigo;
        topBarCol.a = 0.55f;
        Image topBar = UIPrefabBuilder.CreateUIImage("TopBar", hudRt, fillSprite, topBarCol);
        topBar.rectTransform.anchorMin = new Vector2(0f, 1f);
        topBar.rectTransform.anchorMax = new Vector2(1f, 1f);
        topBar.rectTransform.pivot = new Vector2(0.5f, 1f);
        topBar.rectTransform.sizeDelta = new Vector2(0f, 150f);
        topBar.rectTransform.anchoredPosition = Vector2.zero;

        // Hearts (top-left)
        RectTransform heartsGroup = UIPrefabBuilder.CreateUIObject("HeartsGroup", hudRt);
        heartsGroup.anchorMin = new Vector2(0f, 1f);
        heartsGroup.anchorMax = new Vector2(0f, 1f);
        heartsGroup.pivot = new Vector2(0f, 0.5f);
        heartsGroup.sizeDelta = new Vector2(280f, 90f);
        heartsGroup.anchoredPosition = new Vector2(50f, -75f);
        HorizontalLayoutGroup heartsLayout = heartsGroup.gameObject.AddComponent<HorizontalLayoutGroup>();
        heartsLayout.spacing = 16f;
        heartsLayout.childAlignment = TextAnchor.MiddleLeft;
        heartsLayout.childControlWidth = false;
        heartsLayout.childControlHeight = false;

        Image[] heartImages = new Image[3];
        for (int i = 0; i < 3; i++)
        {
            heartImages[i] = UIPrefabBuilder.CreateUIImage($"Heart{i + 1}", heartsGroup, heartSprite, Color.white);
            heartImages[i].rectTransform.sizeDelta = new Vector2(76f, 76f);
        }

        // Timer (top-center)
        RectTransform timerGroup = UIPrefabBuilder.CreateUIObject("TimerGroup", hudRt);
        timerGroup.anchorMin = new Vector2(0.5f, 1f);
        timerGroup.anchorMax = new Vector2(0.5f, 1f);
        timerGroup.sizeDelta = new Vector2(440f, 130f);
        timerGroup.anchoredPosition = new Vector2(0f, -75f);

        TextMeshProUGUI timeLabel = UIPrefabBuilder.CreateTMPText("TimeLabel", timerGroup, "LEVEL 1 · TIME", nunito, 26f, UIPrefabBuilder.MoonWhite);
        timeLabel.rectTransform.sizeDelta = new Vector2(420f, 36f);
        timeLabel.rectTransform.anchoredPosition = new Vector2(0f, 38f);

        TextMeshProUGUI timeText = UIPrefabBuilder.CreateTMPText("TimeText", timerGroup, "45", lilita, 74f, UIPrefabBuilder.MoonWhite);
        timeText.rectTransform.sizeDelta = new Vector2(240f, 84f);
        timeText.rectTransform.anchoredPosition = new Vector2(0f, -14f);

        // ScoreGroup (top-right, left of Pause button)
        RectTransform scoreGroup = UIPrefabBuilder.CreateUIObject("ScoreGroup", hudRt);
        scoreGroup.anchorMin = new Vector2(1f, 1f);
        scoreGroup.anchorMax = new Vector2(1f, 1f);
        scoreGroup.pivot = new Vector2(1f, 0.5f);
        scoreGroup.sizeDelta = new Vector2(300f, 120f);
        scoreGroup.anchoredPosition = new Vector2(-175f, -75f);

        Image hudCrystal = UIPrefabBuilder.CreateUIImage("CrystalCounterIcon", scoreGroup, crystalSprite, Color.white);
        hudCrystal.rectTransform.sizeDelta = new Vector2(54f, 54f);
        hudCrystal.rectTransform.anchoredPosition = new Vector2(-95f, 18f);

        TextMeshProUGUI crystalsText = UIPrefabBuilder.CreateTMPText("CrystalsText", scoreGroup, "0 / 8", lilita, 56f, UIPrefabBuilder.StarGold, TextAlignmentOptions.Left);
        crystalsText.rectTransform.sizeDelta = new Vector2(180f, 68f);
        crystalsText.rectTransform.anchoredPosition = new Vector2(32f, 18f);

        TextMeshProUGUI scoreText = UIPrefabBuilder.CreateTMPText("ScoreText", scoreGroup, "Score 0", nunito, 32f, UIPrefabBuilder.MoonWhite, TextAlignmentOptions.Left);
        scoreText.rectTransform.sizeDelta = new Vector2(200f, 44f);
        scoreText.rectTransform.anchoredPosition = new Vector2(42f, -34f);

        // Pause Button (top-right)
        GameObject pauseBtnObj = (GameObject)PrefabUtility.InstantiatePrefab(styledButtonPrefab, hudRt);
        pauseBtnObj.name = "PauseButton";
        UIPrefabBuilder.ConfigureButtonInstance(pauseBtnObj, string.Empty, UIPrefabBuilder.CrystalPurple, UIPrefabBuilder.MoonWhite, new Vector2(105f, 105f));
        RectTransform pauseBtnRt = pauseBtnObj.GetComponent<RectTransform>();
        pauseBtnRt.anchorMin = new Vector2(1f, 1f);
        pauseBtnRt.anchorMax = new Vector2(1f, 1f);
        pauseBtnRt.anchoredPosition = new Vector2(-95f, -75f);

        Transform pauseLblTf = pauseBtnObj.transform.Find("Label");
        if (pauseLblTf != null) pauseLblTf.gameObject.SetActive(false);

        Image pauseIcon = UIPrefabBuilder.CreateUIImage("PauseIcon", pauseBtnObj.transform, pauseSprite, UIPrefabBuilder.MoonWhite);
        pauseIcon.rectTransform.sizeDelta = new Vector2(52f, 52f);
        pauseIcon.rectTransform.anchoredPosition = new Vector2(0f, 4f);

        Button pauseBtn = pauseBtnObj.GetComponent<Button>();
        UnityEventTools.AddPersistentListener(pauseBtn.onClick, pauseMenu.Pause);

        SerializedObject hudSo = new SerializedObject(hud);
        hudSo.FindProperty("levelLabelText").objectReferenceValue = timeLabel;
        hudSo.FindProperty("scoreText").objectReferenceValue = scoreText;
        hudSo.FindProperty("crystalsText").objectReferenceValue = crystalsText;
        hudSo.FindProperty("timeText").objectReferenceValue = timeText;
        hudSo.FindProperty("scoreGroup").objectReferenceValue = scoreGroup;
        hudSo.FindProperty("pauseButton").objectReferenceValue = pauseBtn;
        SerializedProperty heartsProp = hudSo.FindProperty("hearts");
        heartsProp.arraySize = 3;
        for (int i = 0; i < 3; i++) heartsProp.GetArrayElementAtIndex(i).objectReferenceValue = heartImages[i];
        hudSo.ApplyModifiedPropertiesWithoutUndo();

        // Countdown Text
        TextMeshProUGUI countdownText = UIPrefabBuilder.CreateTMPText("CountdownText", canvas.transform, "LEVEL 1", lilita, 190f, UIPrefabBuilder.StarGold);
        countdownText.rectTransform.sizeDelta = new Vector2(1200f, 280f);
        countdownText.enableAutoSizing = true;
        countdownText.fontSizeMin = 90f;
        countdownText.fontSizeMax = 200f;
        Outline cdOutline = countdownText.gameObject.AddComponent<Outline>();
        cdOutline.effectColor = UIPrefabBuilder.DeepIndigo;
        cdOutline.effectDistance = new Vector2(6f, -6f);
        countdownText.gameObject.SetActive(false);

        // Pause Panel
        PanelAnimator pausePanelAnim = BuildPausePanel(canvas.transform, styledButtonPrefab, panelSprite, fillSprite, lilita, pauseMenu);

        // Settings Panel Instance
        GameObject settingsInstance = (GameObject)PrefabUtility.InstantiatePrefab(settingsPrefab, canvas.transform);
        settingsInstance.name = "SettingsPanel";
        settingsInstance.SetActive(false);

        // Game Over Panel
        GameOverPanel gameOverPanel = BuildGameOverPanel(canvas.transform, styledButtonPrefab, panelSprite, fillSprite, lilita, nunito);

        // Wire GameManager & PauseMenu
        UIPrefabBuilder.SetRef(gameManager, "hud", hud);
        UIPrefabBuilder.SetRef(gameManager, "spawner", spawner);
        UIPrefabBuilder.SetRef(gameManager, "player", player);
        UIPrefabBuilder.SetRef(gameManager, "pauseMenu", pauseMenu);
        UIPrefabBuilder.SetRef(gameManager, "gameOverPanel", gameOverPanel);
        UIPrefabBuilder.SetRef(gameManager, "gameArea", gameArea);
        UIPrefabBuilder.SetRef(gameManager, "countdownText", countdownText);

        UIPrefabBuilder.SetRef(pauseMenu, "pausePanel", pausePanelAnim);
        UIPrefabBuilder.SetRef(pauseMenu, "settingsPanel", settingsInstance.GetComponent<SettingsPanel>());
        UIPrefabBuilder.SetRef(pauseMenu, "settingsPanelAnimator", settingsInstance.GetComponent<PanelAnimator>());
        UIPrefabBuilder.SetRef(pauseMenu, "gameManager", gameManager);

        ValidateSceneNaming(scene);
        EditorSceneManager.SaveScene(scene, Path.Combine(SceneDir, "Game.unity").Replace("\\", "/"));
    }

    private static PanelAnimator BuildPausePanel(
        Transform canvasTransform,
        GameObject styledButtonPrefab,
        Sprite panelSprite,
        Sprite fillSprite,
        TMP_FontAsset lilita,
        PauseMenu pauseMenu)
    {
        RectTransform root = UIPrefabBuilder.CreateUIObject("PausePanel", canvasTransform);
        UIPrefabBuilder.StretchRect(root);

        CanvasGroup cg = root.gameObject.AddComponent<CanvasGroup>();
        cg.alpha = 0f;
        cg.interactable = false;
        cg.blocksRaycasts = false;
        PanelAnimator anim = root.gameObject.AddComponent<PanelAnimator>();

        Image dim = UIPrefabBuilder.CreateUIImage("Dim", root, fillSprite, new Color(0f, 0f, 0f, 0.65f), Image.Type.Simple, true);
        UIPrefabBuilder.StretchRect(dim.rectTransform);

        Image window = UIPrefabBuilder.CreateUIImage("Window", root, panelSprite, UIPrefabBuilder.NightIndigo, Image.Type.Sliced, true);
        window.rectTransform.sizeDelta = new Vector2(700f, 640f);
        Outline outline = window.gameObject.AddComponent<Outline>();
        outline.effectColor = UIPrefabBuilder.CrystalPurple;
        outline.effectDistance = new Vector2(4f, -4f);

        UIPrefabBuilder.SetRef(anim, "window", window.rectTransform);

        TextMeshProUGUI header = UIPrefabBuilder.CreateTMPText("HeaderText", window.transform, "PAUSED", lilita, 86f, UIPrefabBuilder.StarGold);
        header.rectTransform.sizeDelta = new Vector2(600f, 110f);
        header.rectTransform.anchoredPosition = new Vector2(0f, 225f);

        GameObject resumeObj = (GameObject)PrefabUtility.InstantiatePrefab(styledButtonPrefab, window.transform);
        resumeObj.name = "ResumeButton";
        UIPrefabBuilder.ConfigureButtonInstance(resumeObj, "RESUME", UIPrefabBuilder.StarGold, UIPrefabBuilder.NightIndigo, new Vector2(460f, 110f));
        resumeObj.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 70f);
        UnityEventTools.AddPersistentListener(resumeObj.GetComponent<Button>().onClick, pauseMenu.Resume);

        GameObject settingsObj = (GameObject)PrefabUtility.InstantiatePrefab(styledButtonPrefab, window.transform);
        settingsObj.name = "SettingsButton";
        UIPrefabBuilder.ConfigureButtonInstance(settingsObj, "SETTINGS", UIPrefabBuilder.CrystalPurple, UIPrefabBuilder.MoonWhite, new Vector2(460f, 110f));
        settingsObj.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -65f);
        UnityEventTools.AddPersistentListener(settingsObj.GetComponent<Button>().onClick, pauseMenu.OnSettingsClicked);

        GameObject menuObj = (GameObject)PrefabUtility.InstantiatePrefab(styledButtonPrefab, window.transform);
        menuObj.name = "MainMenuButton";
        UIPrefabBuilder.ConfigureButtonInstance(menuObj, "MAIN MENU", UIPrefabBuilder.OrbPink, UIPrefabBuilder.MoonWhite, new Vector2(460f, 110f));
        menuObj.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -200f);
        UnityEventTools.AddPersistentListener(menuObj.GetComponent<Button>().onClick, pauseMenu.OnMainMenuClicked);

        root.gameObject.SetActive(false);
        return anim;
    }

    private static GameOverPanel BuildGameOverPanel(
        Transform canvasTransform,
        GameObject styledButtonPrefab,
        Sprite panelSprite,
        Sprite fillSprite,
        TMP_FontAsset lilita,
        TMP_FontAsset nunito)
    {
        RectTransform root = UIPrefabBuilder.CreateUIObject("GameOverPanel", canvasTransform);
        UIPrefabBuilder.StretchRect(root);

        CanvasGroup cg = root.gameObject.AddComponent<CanvasGroup>();
        cg.alpha = 0f;
        cg.interactable = false;
        cg.blocksRaycasts = false;
        PanelAnimator anim = root.gameObject.AddComponent<PanelAnimator>();
        GameOverPanel panel = root.gameObject.AddComponent<GameOverPanel>();

        Image dim = UIPrefabBuilder.CreateUIImage("Dim", root, fillSprite, new Color(0f, 0f, 0f, 0.7f), Image.Type.Simple, true);
        UIPrefabBuilder.StretchRect(dim.rectTransform);

        Image window = UIPrefabBuilder.CreateUIImage("Window", root, panelSprite, UIPrefabBuilder.NightIndigo, Image.Type.Sliced, true);
        window.rectTransform.sizeDelta = new Vector2(900f, 740f);
        Outline outline = window.gameObject.AddComponent<Outline>();
        outline.effectColor = UIPrefabBuilder.CrystalPurple;
        outline.effectDistance = new Vector2(4f, -4f);

        UIPrefabBuilder.SetRef(anim, "window", window.rectTransform);

        TextMeshProUGUI title = UIPrefabBuilder.CreateTMPText("ResultTitle", window.transform, "LEVEL 1 CLEAR!", lilita, 100f, UIPrefabBuilder.StarGold);
        title.rectTransform.sizeDelta = new Vector2(820f, 140f);
        title.rectTransform.anchoredPosition = new Vector2(0f, 235f);
        title.enableAutoSizing = true;
        title.fontSizeMin = 68f;
        title.fontSizeMax = 100f;

        TextMeshProUGUI subtitle = UIPrefabBuilder.CreateTMPText("ResultSubtitle", window.transform, "You caught all 8 crystals. Level 2 unlocked!", nunito, 34f, UIPrefabBuilder.MoonWhite);
        subtitle.rectTransform.sizeDelta = new Vector2(800f, 80f);
        subtitle.rectTransform.anchoredPosition = new Vector2(0f, 120f);

        TextMeshProUGUI finalScore = UIPrefabBuilder.CreateTMPText("FinalScoreText", window.transform, "Score: 80", lilita, 74f, UIPrefabBuilder.StarGold);
        finalScore.rectTransform.sizeDelta = new Vector2(700f, 100f);
        finalScore.rectTransform.anchoredPosition = new Vector2(0f, 5f);

        TextMeshProUGUI bestScore = UIPrefabBuilder.CreateTMPText("BestScoreText", window.transform, "Best: 80", nunito, 38f, UIPrefabBuilder.MoonWhite);
        bestScore.rectTransform.sizeDelta = new Vector2(600f, 60f);
        bestScore.rectTransform.anchoredPosition = new Vector2(0f, -85f);

        GameObject restartObj = (GameObject)PrefabUtility.InstantiatePrefab(styledButtonPrefab, window.transform);
        restartObj.name = "RestartButton";
        UIPrefabBuilder.ConfigureButtonInstance(restartObj, "NEXT LEVEL", UIPrefabBuilder.StarGold, UIPrefabBuilder.NightIndigo, new Vector2(380f, 110f));
        restartObj.GetComponent<RectTransform>().anchoredPosition = new Vector2(-205f, -235f);
        TMP_Text restartLabel = restartObj.transform.Find("Label")?.GetComponent<TMP_Text>();
        if (restartLabel != null) restartLabel.fontSize = 44f;
        UnityEventTools.AddPersistentListener(restartObj.GetComponent<Button>().onClick, panel.OnRestartClicked);

        GameObject menuObj = (GameObject)PrefabUtility.InstantiatePrefab(styledButtonPrefab, window.transform);
        menuObj.name = "MainMenuButton";
        UIPrefabBuilder.ConfigureButtonInstance(menuObj, "MENU", UIPrefabBuilder.OrbPink, UIPrefabBuilder.MoonWhite, new Vector2(360f, 110f));
        menuObj.GetComponent<RectTransform>().anchoredPosition = new Vector2(205f, -235f);
        UnityEventTools.AddPersistentListener(menuObj.GetComponent<Button>().onClick, panel.OnMainMenuClicked);

        UIPrefabBuilder.SetRef(panel, "panelAnimator", anim);
        UIPrefabBuilder.SetRef(panel, "resultTitle", title);
        UIPrefabBuilder.SetRef(panel, "resultSubtitle", subtitle);
        UIPrefabBuilder.SetRef(panel, "finalScoreText", finalScore);
        UIPrefabBuilder.SetRef(panel, "bestScoreText", bestScore);
        if (restartLabel != null)
        {
            UIPrefabBuilder.SetRef(panel, "primaryButtonLabel", restartLabel);
        }

        root.gameObject.SetActive(false);
        return panel;
    }

    private static GameObject CreateSmallSelectorButton(
        GameObject styledButtonPrefab,
        Transform parent,
        string name,
        string text,
        Vector2 size,
        Vector2 anchoredPos,
        float fontSize)
    {
        GameObject obj = (GameObject)PrefabUtility.InstantiatePrefab(styledButtonPrefab, parent);
        obj.name = name;
        UIPrefabBuilder.ConfigureButtonInstance(obj, text, UIPrefabBuilder.CrystalPurple, UIPrefabBuilder.MoonWhite, size);
        obj.GetComponent<RectTransform>().anchoredPosition = anchoredPos;
        TMP_Text lbl = obj.transform.Find("Label")?.GetComponent<TMP_Text>();
        if (lbl != null)
        {
            lbl.fontSize = fontSize;
            lbl.rectTransform.offsetMin = new Vector2(6f, 12f);
            lbl.rectTransform.offsetMax = new Vector2(-6f, -6f);
        }
        return obj;
    }

    private static void ValidateSceneNaming(Scene scene)
    {
        List<string> badNames = new List<string>();
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            CheckHierarchy(root.transform, badNames);
        }
        if (badNames.Count > 0)
        {
            Debug.LogWarning($"[SceneBuilder] Suspicious names in {scene.name}: {string.Join(", ", badNames)}");
        }
    }

    private static void CheckHierarchy(Transform t, List<string> badNames)
    {
        string n = t.name;
        if (n.Contains("(") || n.Contains("GameObject") || n.Contains("Image") || n.Contains("Text (TMP)") || n.Contains("New"))
        {
            badNames.Add(n);
        }
        foreach (Transform child in t)
        {
            CheckHierarchy(child, badNames);
        }
    }
}
