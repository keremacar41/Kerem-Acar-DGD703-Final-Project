using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

/// <summary>
/// Builds TMP_FontAsset files with ASCII and Turkish character glyphs saved persistently in Assets/Fonts.
/// </summary>
public static class FontAssetGenerator
{
    private const string RequiredCharacters =
        " !\"#$%&'()*+,-./0123456789:;<=>?@ABCDEFGHIJKLMNOPQRSTUVWXYZ[\\]^_`abcdefghijklmnopqrstuvwxyz{|}~" +
        "çğıöşüÇĞİÖŞÜ•·–";

    [MenuItem("Tools/Crystal Catcher/3. Generate TMP Font Assets")]
    public static void Generate()
    {
        CreateFontAsset("Assets/Fonts/LilitaOne-Regular.ttf", "Assets/Fonts/LilitaOne_SDF.asset", "LilitaOne");
        CreateFontAsset("Assets/Fonts/Nunito-Variable.ttf", "Assets/Fonts/Nunito_SDF.asset", "Nunito");
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }

    private static void CreateFontAsset(string ttfPath, string assetPath, string friendlyName)
    {
        Font sourceFont = AssetDatabase.LoadAssetAtPath<Font>(ttfPath);
        if (sourceFont == null)
        {
            Debug.LogError($"[FontAssetGenerator] Font not found at {ttfPath}");
            return;
        }

        if (AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(assetPath) != null)
        {
            AssetDatabase.DeleteAsset(assetPath);
        }

        TMP_FontAsset fontAsset = TMP_FontAsset.CreateFontAsset(
            sourceFont,
            90,
            9,
            GlyphRenderMode.SDFAA,
            1024,
            1024,
            AtlasPopulationMode.Dynamic,
            true);

        if (fontAsset == null)
        {
            Debug.LogError($"[FontAssetGenerator] Failed to create TMP_FontAsset for {ttfPath}");
            return;
        }

        AssetDatabase.CreateAsset(fontAsset, assetPath);

        if (fontAsset.atlasTextures != null && fontAsset.atlasTextures.Length > 0 && fontAsset.atlasTextures[0] != null)
        {
            fontAsset.atlasTextures[0].name = $"{friendlyName} Atlas";
            AssetDatabase.AddObjectToAsset(fontAsset.atlasTextures[0], fontAsset);
        }

        if (fontAsset.material != null)
        {
            fontAsset.material.name = $"{friendlyName} Material";
            AssetDatabase.AddObjectToAsset(fontAsset.material, fontAsset);
        }

        bool added = fontAsset.TryAddCharacters(RequiredCharacters, out string missing);
        if (!added)
        {
            Debug.LogWarning($"[FontAssetGenerator] {friendlyName} missing characters: '{missing}'");
        }

        // Keep Dynamic if any glyphs didn't fit, otherwise lock Static as planned.
        if (fontAsset.characterTable != null && fontAsset.characterTable.Count > 95)
        {
            fontAsset.atlasPopulationMode = AtlasPopulationMode.Static;
        }

        EditorUtility.SetDirty(fontAsset);
        AssetDatabase.SaveAssets();

        TMP_FontAsset reloaded = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(assetPath);
        int count = reloaded != null && reloaded.characterTable != null ? reloaded.characterTable.Count : 0;
        Debug.Log($"[FontAssetGenerator] Saved {assetPath} with {count} glyphs (mode: {reloaded?.atlasPopulationMode}).");
    }
}
