using DG.Tweening;
using TMPro;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

/// <summary>
/// Controls the Main Menu intro animation, 1000-level selector, button actions, and ESC closing of Settings.
/// </summary>
public class MainMenu : MonoBehaviour
{
    public const string PrefBestScore = "BestScore";

    [SerializeField] private RectTransform[] menuButtons;
    [SerializeField] private PanelAnimator settingsPanel;
    [SerializeField] private TMP_Text bestScoreText;
    [SerializeField] private TMP_Text levelTitleText;
    [SerializeField] private float buttonIntroOffsetY = -80f;
    [SerializeField] private float buttonIntroDuration = 0.45f;
    [SerializeField] private float buttonStagger = 0.1f;

    private int selectedLevel = 1;

    private void Start()
    {
        selectedLevel = LevelProgression.GetCurrentLevel();
        RefreshLevelAndScoreText(false);
        PlayButtonIntro();
    }

    private void OnDestroy()
    {
        if (levelTitleText != null) levelTitleText.transform.DOKill();
    }

    private void Update()
    {
        if (settingsPanel != null && settingsPanel.IsOpen)
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                settingsPanel.Hide();
            }
            return;
        }

        if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A))
        {
            ChangeLevel(-1);
        }
        else if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
        {
            ChangeLevel(1);
        }
    }

    public void OnPrevLevelClicked() => ChangeLevel(-1);
    public void OnNextLevelClicked() => ChangeLevel(1);
    public void OnPrevJumpClicked() => ChangeLevel(-50);
    public void OnNextJumpClicked() => ChangeLevel(50);

    private void ChangeLevel(int delta)
    {
        int next = Mathf.Clamp(selectedLevel + delta, 1, LevelProgression.TotalLevels);
        if (next == selectedLevel) return;

        selectedLevel = next;
        LevelProgression.SetCurrentLevel(selectedLevel);
        RefreshLevelAndScoreText(true);
    }

    private void RefreshLevelAndScoreText(bool punch)
    {
        LevelProgression.LevelData cfg = LevelProgression.Evaluate(selectedLevel);
        int best = PlayerPrefs.GetInt(PrefBestScore, 0);

        if (levelTitleText != null)
        {
            levelTitleText.text = $"LEVEL {selectedLevel} / {LevelProgression.TotalLevels}";

            if (punch)
            {
                levelTitleText.transform.DOKill();
                levelTitleText.transform.localScale = Vector3.one;
                levelTitleText.transform.DOPunchScale(Vector3.one * 0.14f, 0.25f, 6, 0.7f)
                    .SetUpdate(true)
                    .SetLink(levelTitleText.gameObject);
            }
        }

        if (bestScoreText != null)
        {
            string prefix = cfg.IsRushLevel ? "RUSH (2x) · " : string.Empty;
            bestScoreText.text = $"{prefix}Goal: {cfg.TargetCrystals} Crystals ({Mathf.RoundToInt(cfg.RoundTime)}s)  ·  Best: {best}";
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
        LevelProgression.SetCurrentLevel(selectedLevel);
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
