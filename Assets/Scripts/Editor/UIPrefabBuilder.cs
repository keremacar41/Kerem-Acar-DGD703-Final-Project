using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Builds reusable UI and gameplay prefabs (StyledButton, SettingsPanel, Crystal, ShadowOrb) in Assets/Prefabs.
/// </summary>
public static class UIPrefabBuilder
{
    public static readonly Color NightIndigo = new Color32(30, 26, 77, 255);
    public static readonly Color DeepIndigo = new Color32(19, 16, 54, 255);
    public static readonly Color CrystalPurple = new Color32(138, 92, 246, 255);
    public static readonly Color StarGold = new Color32(255, 201, 74, 255);
    public static readonly Color OrbPink = new Color32(255, 93, 143, 255);
    public static readonly Color MoonWhite = new Color32(245, 243, 255, 255);

    private const string PrefabDir = "Assets/Prefabs";

    [MenuItem("Tools/Crystal Catcher/4. Build Prefabs")]
    public static void Build()
    {
        Directory.CreateDirectory(PrefabDir);

        TMP_FontAsset lilita = LoadFont("Assets/Fonts/LilitaOne_SDF.asset");
        TMP_FontAsset nunito = LoadFont("Assets/Fonts/Nunito_SDF.asset");

        Sprite buttonSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/UI_Button_Rounded.png");
        Sprite panelSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/UI_Panel_Rounded.png");
        Sprite barFillSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/UI_Bar_Fill.png");
        Sprite crystalSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/UI_Icon_Crystal.png");
        Sprite orbSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/UI_Icon_Orb.png");

        GameObject styledBtnPrefab = BuildStyledButtonPrefab(buttonSprite, lilita);
        BuildSettingsPanelPrefab(styledBtnPrefab, panelSprite, barFillSprite, lilita, nunito);
        BuildFallingItemPrefab("Crystal", crystalSprite, new Vector2(90f, 90f), FallingItem.ItemType.Crystal);
        BuildFallingItemPrefab("ShadowOrb", orbSprite, new Vector2(100f, 100f), FallingItem.ItemType.Orb);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[UIPrefabBuilder] Built prefabs in Assets/Prefabs.");
    }

    public static TMP_FontAsset LoadFont(string path)
    {
        return AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path);
    }

    public static void SetRef(Object target, string fieldName, Object value)
    {
        SerializedObject so = new SerializedObject(target);
        SerializedProperty prop = so.FindProperty(fieldName);
        if (prop == null)
        {
            Debug.LogError($"[UIPrefabBuilder] Property '{fieldName}' not found on {target.GetType().Name}");
            return;
        }
        prop.objectReferenceValue = value;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    public static RectTransform CreateUIObject(string name, Transform parent)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.SetParent(parent, false);
        rt.localScale = Vector3.one;
        return rt;
    }

    public static void StretchRect(RectTransform rt, float padding = 0f)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(padding, padding);
        rt.offsetMax = new Vector2(-padding, -padding);
    }

    public static Image CreateUIImage(string name, Transform parent, Sprite sprite, Color color, Image.Type imageType = Image.Type.Simple, bool raycast = false)
    {
        RectTransform rt = CreateUIObject(name, parent);
        Image img = rt.gameObject.AddComponent<Image>();
        img.sprite = sprite;
        img.color = color;
        img.type = imageType;
        img.raycastTarget = raycast;
        return img;
    }

    public static TextMeshProUGUI CreateTMPText(
        string name,
        Transform parent,
        string text,
        TMP_FontAsset font,
        float fontSize,
        Color color,
        TextAlignmentOptions align = TextAlignmentOptions.Center)
    {
        RectTransform rt = CreateUIObject(name, parent);
        TextMeshProUGUI tmp = rt.gameObject.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        if (font != null) tmp.font = font;
        tmp.fontSize = fontSize;
        tmp.color = color;
        tmp.alignment = align;
        tmp.raycastTarget = false;
        return tmp;
    }

    public static void ConfigureButtonInstance(GameObject buttonObj, string label, Color bgColor, Color labelColor, Vector2? sizeOverride = null)
    {
        Image bg = buttonObj.GetComponent<Image>();
        if (bg != null) bg.color = bgColor;

        RectTransform rt = buttonObj.GetComponent<RectTransform>();
        if (sizeOverride.HasValue && rt != null)
        {
            rt.sizeDelta = sizeOverride.Value;
        }

        Transform labelTf = buttonObj.transform.Find("Label");
        if (labelTf != null)
        {
            TMP_Text tmp = labelTf.GetComponent<TMP_Text>();
            if (tmp != null)
            {
                tmp.text = label;
                tmp.color = labelColor;
            }
        }
    }

    private static GameObject BuildStyledButtonPrefab(Sprite buttonSprite, TMP_FontAsset lilita)
    {
        RectTransform rt = CreateUIObject("StyledButton", null);
        rt.sizeDelta = new Vector2(520f, 120f);

        Image img = rt.gameObject.AddComponent<Image>();
        img.sprite = buttonSprite;
        img.type = Image.Type.Sliced;
        img.color = CrystalPurple;
        img.raycastTarget = true;

        Button btn = rt.gameObject.AddComponent<Button>();
        btn.targetGraphic = img;
        ColorBlock colors = btn.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(1.06f, 1.06f, 1.06f, 1f);
        colors.pressedColor = new Color(0.85f, 0.85f, 0.85f, 1f);
        colors.selectedColor = Color.white;
        colors.disabledColor = new Color(0.6f, 0.6f, 0.6f, 0.6f);
        colors.colorMultiplier = 1f;
        colors.fadeDuration = 0.08f;
        btn.colors = colors;

        rt.gameObject.AddComponent<ButtonPunch>();

        TextMeshProUGUI label = CreateTMPText("Label", rt, "BUTTON", lilita, 54f, MoonWhite, TextAlignmentOptions.Center);
        StretchRect(label.rectTransform, 12f);
        label.rectTransform.offsetMin = new Vector2(12f, 18f);

        string prefabPath = Path.Combine(PrefabDir, "StyledButton.prefab").Replace("\\", "/");
        GameObject saved = PrefabUtility.SaveAsPrefabAsset(rt.gameObject, prefabPath);
        Object.DestroyImmediate(rt.gameObject);
        return saved;
    }

    private static void BuildSettingsPanelPrefab(
        GameObject styledButtonPrefab,
        Sprite panelSprite,
        Sprite barFillSprite,
        TMP_FontAsset lilita,
        TMP_FontAsset nunito)
    {
        RectTransform root = CreateUIObject("SettingsPanel", null);
        StretchRect(root);

        CanvasGroup cg = root.gameObject.AddComponent<CanvasGroup>();
        cg.alpha = 0f;
        cg.interactable = false;
        cg.blocksRaycasts = false;

        PanelAnimator animator = root.gameObject.AddComponent<PanelAnimator>();
        SettingsPanel settingsComp = root.gameObject.AddComponent<SettingsPanel>();

        Image dim = CreateUIImage("Dim", root, barFillSprite, new Color(0.05f, 0.04f, 0.14f, 0.84f), Image.Type.Simple, true);
        StretchRect(dim.rectTransform);

        Image window = CreateUIImage("Window", root, panelSprite, NightIndigo, Image.Type.Sliced, true);
        window.rectTransform.sizeDelta = new Vector2(900f, 700f);
        window.rectTransform.anchoredPosition = Vector2.zero;
        Outline outline = window.gameObject.AddComponent<Outline>();
        outline.effectColor = CrystalPurple;
        outline.effectDistance = new Vector2(4f, -4f);

        SetRef(animator, "window", window.rectTransform);
        SetRef(settingsComp, "panelAnimator", animator);

        TextMeshProUGUI header = CreateTMPText("HeaderText", window.transform, "SETTINGS", lilita, 80f, StarGold);
        header.rectTransform.sizeDelta = new Vector2(760f, 110f);
        header.rectTransform.anchoredPosition = new Vector2(0f, 255f);

        // Volume Row
        RectTransform volumeRow = CreateUIObject("VolumeRow", window.transform);
        volumeRow.sizeDelta = new Vector2(780f, 80f);
        volumeRow.anchoredPosition = new Vector2(0f, 125f);

        TextMeshProUGUI volumeLabel = CreateTMPText("VolumeLabel", volumeRow, "Volume", nunito, 42f, MoonWhite, TextAlignmentOptions.Left);
        volumeLabel.rectTransform.sizeDelta = new Vector2(240f, 70f);
        volumeLabel.rectTransform.anchoredPosition = new Vector2(-260f, 0f);

        Slider volumeSlider = CreateStyledSlider("VolumeSlider", volumeRow, panelSprite, barFillSprite);
        RectTransform sliderRt = volumeSlider.GetComponent<RectTransform>();
        sliderRt.sizeDelta = new Vector2(360f, 36f);
        sliderRt.anchoredPosition = new Vector2(55f, 0f);
        volumeSlider.minValue = 0f;
        volumeSlider.maxValue = 1f;
        volumeSlider.value = 0.8f;

        TextMeshProUGUI volumeValue = CreateTMPText("VolumeValueText", volumeRow, "80%", nunito, 38f, StarGold, TextAlignmentOptions.Right);
        volumeValue.rectTransform.sizeDelta = new Vector2(120f, 70f);
        volumeValue.rectTransform.anchoredPosition = new Vector2(320f, 0f);

        SetRef(settingsComp, "volumeSlider", volumeSlider);
        SetRef(settingsComp, "volumeValueText", volumeValue);

        // Music Row
        RectTransform musicRow = CreateUIObject("MusicRow", window.transform);
        musicRow.sizeDelta = new Vector2(780f, 80f);
        musicRow.anchoredPosition = new Vector2(0f, 10f);

        TextMeshProUGUI musicLabel = CreateTMPText("MusicLabel", musicRow, "Music", nunito, 42f, MoonWhite, TextAlignmentOptions.Left);
        musicLabel.rectTransform.sizeDelta = new Vector2(240f, 70f);
        musicLabel.rectTransform.anchoredPosition = new Vector2(-260f, 0f);

        Toggle musicToggle = CreateStyledToggle("MusicToggle", musicRow, panelSprite);
        RectTransform toggleRt = musicToggle.GetComponent<RectTransform>();
        toggleRt.sizeDelta = new Vector2(64f, 64f);
        toggleRt.anchoredPosition = new Vector2(-93f, 0f);
        musicToggle.isOn = true;

        SetRef(settingsComp, "musicToggle", musicToggle);

        // Quality Row
        RectTransform qualityRow = CreateUIObject("QualityRow", window.transform);
        qualityRow.sizeDelta = new Vector2(780f, 90f);
        qualityRow.anchoredPosition = new Vector2(0f, -110f);

        TextMeshProUGUI qualityLabel = CreateTMPText("QualityLabel", qualityRow, "Quality", nunito, 42f, MoonWhite, TextAlignmentOptions.Left);
        qualityLabel.rectTransform.sizeDelta = new Vector2(240f, 70f);
        qualityLabel.rectTransform.anchoredPosition = new Vector2(-260f, 0f);

        TMP_Dropdown qualityDropdown = CreateStyledDropdown("QualityDropdown", qualityRow, panelSprite, nunito);
        RectTransform ddRt = qualityDropdown.GetComponent<RectTransform>();
        ddRt.sizeDelta = new Vector2(420f, 68f);
        ddRt.anchoredPosition = new Vector2(85f, 0f);

        SetRef(settingsComp, "qualityDropdown", qualityDropdown);

        // Back Button
        GameObject backBtnObj = (GameObject)PrefabUtility.InstantiatePrefab(styledButtonPrefab, window.transform);
        backBtnObj.name = "BackButton";
        ConfigureButtonInstance(backBtnObj, "BACK", CrystalPurple, MoonWhite, new Vector2(360f, 105f));
        RectTransform backRt = backBtnObj.GetComponent<RectTransform>();
        backRt.anchoredPosition = new Vector2(0f, -245f);
        Button backBtn = backBtnObj.GetComponent<Button>();
        UnityEventTools.AddPersistentListener(backBtn.onClick, settingsComp.OnBackClicked);

        root.gameObject.SetActive(false);

        string prefabPath = Path.Combine(PrefabDir, "SettingsPanel.prefab").Replace("\\", "/");
        PrefabUtility.SaveAsPrefabAsset(root.gameObject, prefabPath);
        Object.DestroyImmediate(root.gameObject);
    }

    private static Slider CreateStyledSlider(string name, Transform parent, Sprite panelSprite, Sprite fillSprite)
    {
        DefaultControls.Resources res = new DefaultControls.Resources
        {
            background = panelSprite,
            standard = panelSprite,
            knob = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd")
        };

        GameObject go = DefaultControls.CreateSlider(res);
        go.name = name;
        go.transform.SetParent(parent, false);
        CleanChildNames(go.transform);

        Image bgImg = go.transform.Find("Background")?.GetComponent<Image>();
        if (bgImg != null)
        {
            bgImg.sprite = panelSprite;
            bgImg.type = Image.Type.Sliced;
            bgImg.color = DeepIndigo;
        }

        Image fillImg = go.transform.Find("FillArea/Fill")?.GetComponent<Image>();
        if (fillImg != null)
        {
            fillImg.sprite = fillSprite;
            fillImg.type = Image.Type.Simple;
            fillImg.color = CrystalPurple;
        }

        Image handleImg = go.transform.Find("HandleSlideArea/Handle")?.GetComponent<Image>();
        if (handleImg != null)
        {
            handleImg.color = StarGold;
            handleImg.preserveAspect = true;
            handleImg.rectTransform.sizeDelta = new Vector2(40f, 8f);
        }

        return go.GetComponent<Slider>();
    }

    private static Toggle CreateStyledToggle(string name, Transform parent, Sprite panelSprite)
    {
        DefaultControls.Resources res = new DefaultControls.Resources
        {
            background = panelSprite,
            checkmark = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Checkmark.psd")
        };

        GameObject go = DefaultControls.CreateToggle(res);
        go.name = name;
        go.transform.SetParent(parent, false);

        Transform legacyLabel = go.transform.Find("Label");
        if (legacyLabel != null)
        {
            Object.DestroyImmediate(legacyLabel.gameObject);
        }

        CleanChildNames(go.transform);

        RectTransform bgRt = go.transform.Find("Background")?.GetComponent<RectTransform>();
        if (bgRt != null)
        {
            StretchRect(bgRt);
            Image bgImg = bgRt.GetComponent<Image>();
            if (bgImg != null)
            {
                bgImg.sprite = panelSprite;
                bgImg.type = Image.Type.Sliced;
                bgImg.color = DeepIndigo;
            }
        }

        RectTransform checkRt = go.transform.Find("Background/Checkmark")?.GetComponent<RectTransform>();
        if (checkRt != null)
        {
            StretchRect(checkRt, 10f);
            Image checkImg = checkRt.GetComponent<Image>();
            if (checkImg != null)
            {
                checkImg.color = StarGold;
            }
        }

        return go.GetComponent<Toggle>();
    }

    private static TMP_Dropdown CreateStyledDropdown(string name, Transform parent, Sprite panelSprite, TMP_FontAsset nunito)
    {
        TMP_DefaultControls.Resources res = new TMP_DefaultControls.Resources
        {
            standard = panelSprite,
            background = panelSprite,
            dropdown = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/DropdownArrow.psd"),
            checkmark = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Checkmark.psd"),
            mask = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UIMask.psd")
        };

        GameObject go = TMP_DefaultControls.CreateDropdown(res);
        go.name = name;
        go.transform.SetParent(parent, false);
        CleanChildNames(go.transform);

        Image bgImg = go.GetComponent<Image>();
        if (bgImg != null)
        {
            bgImg.sprite = panelSprite;
            bgImg.type = Image.Type.Sliced;
            bgImg.color = DeepIndigo;
        }

        Image arrowImg = go.transform.Find("Arrow")?.GetComponent<Image>();
        if (arrowImg != null)
        {
            arrowImg.color = StarGold;
            arrowImg.rectTransform.sizeDelta = new Vector2(30f, 30f);
            arrowImg.rectTransform.anchoredPosition = new Vector2(-24f, 0f);
        }

        TMP_Text mainLabel = go.transform.Find("Label")?.GetComponent<TMP_Text>();
        if (mainLabel != null)
        {
            if (nunito != null) mainLabel.font = nunito;
            mainLabel.fontSize = 32f;
            mainLabel.color = MoonWhite;
        }

        Transform templateTf = go.transform.Find("Template");
        if (templateTf != null)
        {
            Image templateBg = templateTf.GetComponent<Image>();
            if (templateBg != null)
            {
                templateBg.sprite = panelSprite;
                templateBg.type = Image.Type.Sliced;
                templateBg.color = DeepIndigo;
            }

            Image itemBg = templateTf.Find("Viewport/Content/Item/ItemBackground")?.GetComponent<Image>();
            if (itemBg != null) itemBg.color = NightIndigo;

            Image itemCheck = templateTf.Find("Viewport/Content/Item/ItemCheckmark")?.GetComponent<Image>();
            if (itemCheck != null) itemCheck.color = StarGold;

            TMP_Text itemLabel = templateTf.Find("Viewport/Content/Item/ItemLabel")?.GetComponent<TMP_Text>();
            if (itemLabel != null)
            {
                if (nunito != null) itemLabel.font = nunito;
                itemLabel.fontSize = 30f;
                itemLabel.color = MoonWhite;
            }
        }

        TMP_Dropdown dd = go.GetComponent<TMP_Dropdown>();
        dd.ClearOptions();
        dd.AddOptions(new System.Collections.Generic.List<string>(QualitySettings.names));
        dd.value = QualitySettings.GetQualityLevel();
        dd.RefreshShownValue();
        return dd;
    }

    private static void CleanChildNames(Transform root)
    {
        foreach (Transform child in root)
        {
            child.name = child.name.Replace(" ", "");
            CleanChildNames(child);
        }
    }

    private static void BuildFallingItemPrefab(string prefabName, Sprite sprite, Vector2 size, FallingItem.ItemType type)
    {
        RectTransform rt = CreateUIObject(prefabName, null);
        rt.sizeDelta = size;

        Image img = rt.gameObject.AddComponent<Image>();
        img.sprite = sprite;
        img.color = Color.white;
        img.raycastTarget = false;

        FallingItem item = rt.gameObject.AddComponent<FallingItem>();
        SerializedObject so = new SerializedObject(item);
        SerializedProperty typeProp = so.FindProperty("itemType");
        if (typeProp != null)
        {
            typeProp.enumValueIndex = (int)type;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        string prefabPath = Path.Combine(PrefabDir, $"{prefabName}.prefab").Replace("\\", "/");
        PrefabUtility.SaveAsPrefabAsset(rt.gameObject, prefabPath);
        Object.DestroyImmediate(rt.gameObject);
    }
}
