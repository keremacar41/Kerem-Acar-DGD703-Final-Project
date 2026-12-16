using DG.Tweening;
using TMPro;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

/// <summary>
/// Controls the Main Menu intro animation, button actions, best score display, and ESC closing of Settings.
/// </summary>
public class MainMenu : MonoBehaviour
{
    public const string PrefBestScore = "BestScore";

    [SerializeField] private RectTransform[] menuButtons;
    [SerializeField] private PanelAnimator settingsPanel;
    [SerializeField] private TMP_Text bestScoreText;
    [SerializeField] private float buttonIntroOffsetY = -80f;
    [SerializeField] private float buttonIntroDuration = 0.45f;
    [SerializeField] private float buttonStagger = 0.1f;

    private void Start()
    {
        int best = PlayerPrefs.GetInt(PrefBestScore, 0);
        if (bestScoreText != null)
        {
            bestScoreText.text = $"Best: {best}";
        }

        PlayButtonIntro();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && settingsPanel != null && settingsPanel.IsOpen)
        {
            settingsPanel.Hide();
        }
    }

    private void PlayButtonIntro()
    {
        if (menuButtons == null) return;

        for (int i = 0; i < menuButtons.Length; i++)
        {
            RectTransform btn = menuButtons[i];
            if (btn == null) continue;

            Vector3 targetPos = btn.localPosition;
            Vector3 targetScale = btn.localScale;
            btn.localPosition = targetPos + new Vector3(0f, buttonIntroOffsetY, 0f);
            btn.localScale = targetScale * 0.8f;

            float delay = i * buttonStagger;
            btn.DOLocalMove(targetPos, buttonIntroDuration)
                .SetDelay(delay)
                .SetEase(Ease.OutBack)
                .SetUpdate(true)
                .SetLink(btn.gameObject);

            btn.DOScale(targetScale, buttonIntroDuration)
                .SetDelay(delay)
                .SetEase(Ease.OutBack)
                .SetUpdate(true)
                .SetLink(btn.gameObject);
        }
    }

    public void OnPlayClicked()
    {
        ScreenFader.LoadScene("Game");
    }

    public void OnSettingsClicked()
    {
        if (settingsPanel != null)
        {
            settingsPanel.Show();
        }
    }

    public void OnQuitClicked()
    {
        Application.Quit();
#if UNITY_EDITOR
        EditorApplication.isPlaying = false;
#endif
    }
}
