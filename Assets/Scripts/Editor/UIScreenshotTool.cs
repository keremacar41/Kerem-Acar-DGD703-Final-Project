using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Captures 1920x1080 PNG screenshots of all 6 screens for visual layout verification.
/// </summary>
public static class UIScreenshotTool
{
    private const string OutputDir = @"C:\Users\keremm\.gemini\antigravity\brain\97894db3-bdbf-4634-9565-b98c9a3aca68\scratch\shots";

    [MenuItem("Tools/Crystal Catcher/Capture All UI Screenshots")]
    public static void CaptureAll()
    {
        Directory.CreateDirectory(OutputDir);

        CaptureSceneView("Assets/Scenes/Splash.unity", "Splash_Screen.png", () =>
        {
            GameObject fillObj = GameObject.Find("Canvas/LoadingBar/BarMask/BarFill");
            if (fillObj != null)
            {
                UnityEngine.UI.Image fillImg = fillObj.GetComponent<UnityEngine.UI.Image>();
                if (fillImg != null) fillImg.fillAmount = 0.65f;
            }
            GameObject txtObj = GameObject.Find("Canvas/LoadingText");
            if (txtObj != null)
            {
                TMPro.TMP_Text tmp = txtObj.GetComponent<TMPro.TMP_Text>();
                if (tmp != null) tmp.text = "Loading 65%";
            }
        });
        CaptureSceneView("Assets/Scenes/MainMenu.unity", "MainMenu_Screen.png", null);
        CaptureSceneView("Assets/Scenes/MainMenu.unity", "Settings_Screen.png", () => ShowPanel("Canvas/SettingsPanel"));
        CaptureSceneView("Assets/Scenes/Game.unity", "GameHUD_Screen.png", null);
        CaptureSceneView("Assets/Scenes/Game.unity", "Pause_Screen.png", () => ShowPanel("Canvas/PausePanel"));
        CaptureSceneView("Assets/Scenes/Game.unity", "GameOver_Screen.png", () => ShowPanel("Canvas/GameOverPanel"));

        // Reopen MainMenu cleanly without saving temporary camera changes.
        EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity", OpenSceneMode.Single);
        Debug.Log($"[UIScreenshotTool] Captured 6 screenshots to {OutputDir}");
    }

    private static void ShowPanel(string path)
    {
        GameObject panel = GameObject.Find(path);
        if (panel == null)
        {
            // Inactive objects aren't returned by GameObject.Find; search under Canvas.
            GameObject canvas = GameObject.Find("Canvas");
            if (canvas != null)
            {
                string childName = path.Replace("Canvas/", string.Empty);
                Transform tf = canvas.transform.Find(childName);
                if (tf != null) panel = tf.gameObject;
            }
        }
        if (panel == null) return;

        panel.SetActive(true);
        CanvasGroup cg = panel.GetComponent<CanvasGroup>();
        if (cg != null)
        {
            cg.alpha = 1f;
            cg.interactable = true;
            cg.blocksRaycasts = true;
        }
        Transform window = panel.transform.Find("Window");
        if (window != null) window.localScale = Vector3.one;
    }

    private static void CaptureSceneView(string scenePath, string fileName, System.Action beforeRender)
    {
        EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
        beforeRender?.Invoke();

        Camera cam = Camera.main;
        if (cam == null)
        {
            Debug.LogError($"[UIScreenshotTool] No MainCamera in {scenePath}");
            return;
        }

        Canvas[] canvases = Object.FindObjectsByType<Canvas>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
        foreach (Canvas c in canvases)
        {
            c.renderMode = RenderMode.ScreenSpaceCamera;
            c.worldCamera = cam;
            c.planeDistance = 5f;
        }
        Canvas.ForceUpdateCanvases();

        int w = 1920;
        int h = 1080;
        RenderTexture rt = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32);
        RenderTexture prevActive = RenderTexture.active;
        RenderTexture prevTarget = cam.targetTexture;

        cam.targetTexture = rt;
        cam.Render();

        RenderTexture.active = rt;
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
        tex.Apply();

        cam.targetTexture = prevTarget;
        RenderTexture.active = prevActive;
        Object.DestroyImmediate(rt);

        File.WriteAllBytes(Path.Combine(OutputDir, fileName), tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
    }
}
