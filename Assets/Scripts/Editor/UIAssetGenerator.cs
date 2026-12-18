using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Generates clean anti-aliased UI sprites (buttons, panels, icons, catcher) and configures their import settings.
/// </summary>
public static class UIAssetGenerator
{
    private const string OutputDir = "Assets/Art/UI";

    [MenuItem("Tools/Crystal Catcher/1. Generate UI Assets")]
    public static void Generate()
    {
        Directory.CreateDirectory(OutputDir);

        WriteRoundedButton(Path.Combine(OutputDir, "UI_Button_Rounded.png"), 128, 32f, 12f);
        WriteRoundedPanel(Path.Combine(OutputDir, "UI_Panel_Rounded.png"), 128, 40f, 3f);
        WriteSolidWhite(Path.Combine(OutputDir, "UI_Bar_Fill.png"), 32);
        WriteHeartIcon(Path.Combine(OutputDir, "UI_Icon_Heart.png"), 128);
        WriteCrystalIcon(Path.Combine(OutputDir, "UI_Icon_Crystal.png"), 128);
        WriteOrbIcon(Path.Combine(OutputDir, "UI_Icon_Orb.png"), 128);
        WritePauseIcon(Path.Combine(OutputDir, "UI_Icon_Pause.png"), 128);
        WriteCatcherSprite(Path.Combine(OutputDir, "UI_Player_Catcher.png"), 256, 96);

        AssetDatabase.Refresh();

        ConfigureSpriteImporter(Path.Combine(OutputDir, "UI_Button_Rounded.png"), 128, new Vector4(40, 40, 40, 40));
        ConfigureSpriteImporter(Path.Combine(OutputDir, "UI_Panel_Rounded.png"), 128, new Vector4(48, 48, 48, 48));
        ConfigureSpriteImporter(Path.Combine(OutputDir, "UI_Bar_Fill.png"), 32, Vector4.zero);
        ConfigureSpriteImporter(Path.Combine(OutputDir, "UI_Icon_Heart.png"), 128, Vector4.zero);
        ConfigureSpriteImporter(Path.Combine(OutputDir, "UI_Icon_Crystal.png"), 128, Vector4.zero);
        ConfigureSpriteImporter(Path.Combine(OutputDir, "UI_Icon_Orb.png"), 128, Vector4.zero);
        ConfigureSpriteImporter(Path.Combine(OutputDir, "UI_Icon_Pause.png"), 128, Vector4.zero);
        ConfigureSpriteImporter(Path.Combine(OutputDir, "UI_Player_Catcher.png"), 256, Vector4.zero);
        ConfigureSpriteImporter(Path.Combine(OutputDir, "UI_Background_Valley.png"), 2048, Vector4.zero);

        Debug.Log("[UIAssetGenerator] Generated and imported UI sprites.");
    }

    private static void ConfigureSpriteImporter(string assetPath, int maxSize, Vector4 border)
    {
        string normalized = assetPath.Replace("\\", "/");
        TextureImporter importer = AssetImporter.GetAtPath(normalized) as TextureImporter;
        if (importer == null) return;

        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.alphaIsTransparency = true;
        importer.mipmapEnabled = false;
        importer.wrapMode = TextureWrapMode.Clamp;
        importer.filterMode = FilterMode.Bilinear;
        importer.maxTextureSize = maxSize;
        importer.spriteBorder = border;
        importer.SaveAndReimport();
    }

    private static float SdRoundedBox(Vector2 p, Vector2 halfSize, float radius)
    {
        Vector2 q = new Vector2(Mathf.Abs(p.x), Mathf.Abs(p.y)) - halfSize + new Vector2(radius, radius);
        return Mathf.Min(Mathf.Max(q.x, q.y), 0f) + Vector2.Max(q, Vector2.zero).magnitude - radius;
    }

    private static float SmoothStep(float edge0, float edge1, float x)
    {
        float t = Mathf.Clamp01((x - edge0) / (edge1 - edge0));
        return t * t * (3f - 2f * t);
    }

    private static float AlphaFromSdf(float dist, float aaWidth = 1.25f)
    {
        return 1f - SmoothStep(-aaWidth, aaWidth, dist);
    }

    private static void WritePng(string path, Texture2D tex)
    {
        byte[] bytes = tex.EncodeToPNG();
        File.WriteAllBytes(path, bytes);
        Object.DestroyImmediate(tex);
    }

    private static void WriteRoundedButton(string path, int size, float radius, float lipHeight)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        Vector2 half = new Vector2(size * 0.5f - 2f, size * 0.5f - 2f);
        Vector2 center = new Vector2(size * 0.5f, size * 0.5f);

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                Vector2 p = new Vector2(x + 0.5f, y + 0.5f) - center;
                float outerDist = SdRoundedBox(p, half, radius);
                float alpha = AlphaFromSdf(outerDist);

                // Inner main body sits shifted up by lipHeight so the bottom exposes a darker 3D lip.
                Vector2 bodyCenter = new Vector2(0f, lipHeight * 0.5f);
                Vector2 bodyHalf = new Vector2(half.x, half.y - lipHeight * 0.5f);
                float bodyDist = SdRoundedBox(p - bodyCenter, bodyHalf, Mathf.Max(4f, radius - 2f));
                float bodyBlend = AlphaFromSdf(bodyDist, 1.0f);

                float shade = Mathf.Lerp(0.72f, 1f, bodyBlend);
                // Subtle top edge highlight inside the body.
                if (bodyDist < -2f && bodyDist > -5f && p.y > 0f)
                {
                    shade = Mathf.Min(1f, shade + 0.04f);
                }

                tex.SetPixel(x, y, new Color(shade, shade, shade, alpha));
            }
        }
        tex.Apply();
        WritePng(path, tex);
    }

    private static void WriteRoundedPanel(string path, int size, float radius, float borderThickness)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        Vector2 half = new Vector2(size * 0.5f - 2f, size * 0.5f - 2f);
        Vector2 center = new Vector2(size * 0.5f, size * 0.5f);

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                Vector2 p = new Vector2(x + 0.5f, y + 0.5f) - center;
                float dist = SdRoundedBox(p, half, radius);
                float alpha = AlphaFromSdf(dist);
                float inner = AlphaFromSdf(dist + borderThickness, 1.0f);
                float shade = Mathf.Lerp(0.88f, 1f, inner);
                tex.SetPixel(x, y, new Color(shade, shade, shade, alpha));
            }
        }
        tex.Apply();
        WritePng(path, tex);
    }

    private static void WriteSolidWhite(string path, int size)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        Color[] pixels = new Color[size * size];
        for (int i = 0; i < pixels.Length; i++) pixels[i] = Color.white;
        tex.SetPixels(pixels);
        tex.Apply();
        WritePng(path, tex);
    }

    private static void WriteHeartIcon(string path, int size)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        Color pink = new Color32(255, 93, 143, 255);
        Color darkPink = new Color32(215, 55, 110, 255);

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float nx = (x + 0.5f) / size * 2.6f - 1.3f;
                float ny = (y + 0.5f) / size * 2.6f - 1.15f;

                // Implicit heart curve: (x^2 + y^2 - 1)^3 - x^2*y^3 <= 0
                float x2 = nx * nx;
                float y2 = ny * ny;
                float a = x2 + y2 - 0.85f;
                float val = a * a * a - x2 * (ny * ny * ny) * 1.1f;

                // Approximate pixel distance for smooth anti-aliasing
                float alpha = 1f - SmoothStep(-0.06f, 0.06f, val);
                float grad = Mathf.InverseLerp(-0.9f, 0.9f, ny);
                Color col = Color.Lerp(darkPink, pink, grad);

                float highlightDist = Vector2.Distance(new Vector2(nx, ny), new Vector2(-0.42f, 0.42f));
                float hi = 1f - SmoothStep(0.08f, 0.24f, highlightDist);
                col = Color.Lerp(col, Color.white, hi * 0.55f);

                tex.SetPixel(x, y, new Color(col.r, col.g, col.b, alpha));
            }
        }
        tex.Apply();
        WritePng(path, tex);
    }

    private static void WriteCrystalIcon(string path, int size)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        Color baseViolet = new Color32(148, 108, 255, 255);
        Color brightFacet = new Color32(226, 208, 255, 255);
        Color darkFacet = new Color32(102, 62, 210, 255);
        Color edgeGlow = new Color32(255, 245, 255, 255);

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float nx = (x + 0.5f) / size * 2f - 1f;
                float ny = (y + 0.5f) / size * 2f - 1f;

                // Elongated diamond/gem SDF
                float d = Mathf.Abs(nx) / 0.58f + Mathf.Abs(ny) / 0.88f - 1f;
                float alpha = 1f - SmoothStep(-0.04f, 0.04f, d);

                Color col = baseViolet;
                if (nx < 0f && ny >= 0f) col = brightFacet;
                else if (nx >= 0f && ny < 0f) col = darkFacet;
                else if (nx < 0f && ny < 0f) col = Color.Lerp(baseViolet, darkFacet, 0.45f);
                else col = Color.Lerp(baseViolet, brightFacet, 0.4f);

                // Inner diamond facet
                float innerD = Mathf.Abs(nx) / 0.28f + Mathf.Abs(ny) / 0.46f - 1f;
                float innerMask = 1f - SmoothStep(-0.05f, 0.05f, innerD);
                col = Color.Lerp(col, edgeGlow, innerMask * 0.35f);

                // Crisp bright rim
                float rim = SmoothStep(-0.12f, -0.02f, d) * alpha;
                col = Color.Lerp(col, edgeGlow, rim * 0.5f);

                tex.SetPixel(x, y, new Color(col.r, col.g, col.b, alpha));
            }
        }
        tex.Apply();
        WritePng(path, tex);
    }

    private static void WriteOrbIcon(string path, int size)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        Color coreDark = new Color32(28, 5, 8, 255);
        Color midCrimson = new Color32(175, 18, 24, 255);
        Color dangerRed = new Color32(255, 42, 32, 255);
        Color hotOrange = new Color32(255, 118, 24, 255);

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float nx = (x + 0.5f) / size * 2f - 1f;
                float ny = (y + 0.5f) / size * 2f - 1f;
                float r = Mathf.Sqrt(nx * nx + ny * ny);
                float angle = Mathf.Atan2(ny, nx);

                // 8-point spiky hazard silhouette
                float spikeWave = Mathf.Pow(Mathf.Abs(Mathf.Cos(angle * 4f)), 1.8f);
                float bodyRadius = 0.66f + 0.20f * spikeWave;

                float solidAlpha = 1f - SmoothStep(bodyRadius - 0.04f, bodyRadius + 0.03f, r);
                float haloAlpha = (1f - SmoothStep(bodyRadius - 0.06f, Mathf.Min(0.99f, bodyRadius + 0.16f), r)) * 0.50f;
                float alpha = Mathf.Max(solidAlpha, haloAlpha);

                Color col = Color.Lerp(coreDark, midCrimson, SmoothStep(0.28f, 0.60f, r));
                float rim = SmoothStep(bodyRadius - 0.18f, bodyRadius - 0.02f, r);
                col = Color.Lerp(col, dangerRed, rim);
                float tipGlow = SmoothStep(0.68f, 0.84f, r);
                col = Color.Lerp(col, hotOrange, tipGlow * 0.75f);

                // Glowing fiery hazard X / cross core so it reads immediately as danger
                float diag1 = Mathf.Abs(nx - ny) * 0.7071f;
                float diag2 = Mathf.Abs(nx + ny) * 0.7071f;
                float crossDist = Mathf.Min(diag1, diag2);
                float crossMask = (1f - SmoothStep(0.055f, 0.095f, crossDist)) * (1f - SmoothStep(0.30f, 0.36f, r));
                col = Color.Lerp(col, hotOrange, crossMask * 0.95f);

                tex.SetPixel(x, y, new Color(col.r, col.g, col.b, alpha));
            }
        }
        tex.Apply();
        WritePng(path, tex);
    }

    private static void WritePauseIcon(string path, int size)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        Vector2 center = new Vector2(size * 0.5f, size * 0.5f);
        Vector2 barHalf = new Vector2(size * 0.11f, size * 0.30f);
        float offsetX = size * 0.18f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                Vector2 p = new Vector2(x + 0.5f, y + 0.5f) - center;
                float leftD = SdRoundedBox(p - new Vector2(-offsetX, 0f), barHalf, 6f);
                float rightD = SdRoundedBox(p - new Vector2(offsetX, 0f), barHalf, 6f);
                float dist = Mathf.Min(leftD, rightD);
                float alpha = AlphaFromSdf(dist);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
            }
        }
        tex.Apply();
        WritePng(path, tex);
    }

    private static void WriteCatcherSprite(string path, int width, int height)
    {
        Texture2D tex = new Texture2D(width, height, TextureFormat.RGBA32, false);
        Vector2 center = new Vector2(width * 0.5f, height * 0.5f);
        Vector2 half = new Vector2(width * 0.5f - 4f, height * 0.5f - 4f);

        Color cyanBody = new Color32(34, 211, 238, 255);
        Color lightAqua = new Color32(165, 243, 252, 255);
        Color deepTeal = new Color32(3, 105, 161, 255);

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                Vector2 p = new Vector2(x + 0.5f, y + 0.5f) - center;
                float dist = SdRoundedBox(p, half, 26f);
                float alpha = AlphaFromSdf(dist);

                float ny = p.y / half.y;
                Color col = ny > 0.35f ? lightAqua : (ny < -0.45f ? deepTeal : cyanBody);

                // Subtle curved inner dish highlight along top center
                if (ny > 0.48f && Mathf.Abs(p.x) < half.x * 0.78f)
                {
                    col = Color.Lerp(col, Color.white, 0.35f);
                }

                tex.SetPixel(x, y, new Color(col.r, col.g, col.b, alpha));
            }
        }
        tex.Apply();
        WritePng(path, tex);
    }
}
