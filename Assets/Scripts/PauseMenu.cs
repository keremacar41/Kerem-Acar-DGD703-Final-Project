using UnityEngine;

/// <summary>
/// Controls pausing, resuming, opening Settings from Pause, and returning to Main Menu.
/// </summary>
public class PauseMenu : MonoBehaviour
{
    [SerializeField] private PanelAnimator pausePanel;
    [SerializeField] private SettingsPanel settingsPanel;
    [SerializeField] private PanelAnimator settingsPanelAnimator;
    [SerializeField] private GameManager gameManager;

    private void Awake()
    {
        if (gameManager == null)
        {
            gameManager = FindFirstObjectByType<GameManager>();
        }
        if (settingsPanel != null)
        {
            settingsPanel.Closed += HandleSettingsClosed;
        }
    }

    private void OnDestroy()
    {
        if (settingsPanel != null)
        {
            settingsPanel.Closed -= HandleSettingsClosed;
        }
    }

    public void HandleEscape()
    {
        if (settingsPanelAnimator != null && settingsPanelAnimator.IsOpen)
        {
            settingsPanel.OnBackClicked();
            return;
        }

        Toggle();
    }

    public void Toggle()
    {
        if (pausePanel != null && pausePanel.IsOpen)
        {
            Resume();
        }
        else
        {
            Pause();
        }
    }

    public void Pause()
    {
        if (gameManager != null && gameManager.State != GameManager.GameState.Playing) return;

        Time.timeScale = 0f;
        if (gameManager != null) gameManager.SetPaused(true);
        if (pausePanel != null) pausePanel.Show();
    }

    public void Resume()
    {
        if (pausePanel != null)
        {
            pausePanel.Hide(() =>
            {
                Time.timeScale = 1f;
                if (gameManager != null) gameManager.SetPaused(false);
            });
        }
        else
        {
            Time.timeScale = 1f;
            if (gameManager != null) gameManager.SetPaused(false);
        }
    }

    public void OnSettingsClicked()
    {
        if (pausePanel != null)
        {
            pausePanel.Hide(() =>
            {
                if (settingsPanelAnimator != null) settingsPanelAnimator.Show();
            });
        }
        else if (settingsPanelAnimator != null)
        {
            settingsPanelAnimator.Show();
        }
    }

    public void OnMainMenuClicked()
    {
        ScreenFader.LoadScene("MainMenu");
    }

    private void HandleSettingsClosed()
    {
        if (gameManager != null && gameManager.State == GameManager.GameState.Paused && pausePanel != null)
        {
            pausePanel.Show();
        }
    }
}
