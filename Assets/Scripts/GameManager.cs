using System.Collections;
using DG.Tweening;
using TMPro;
using UnityEngine;

/// <summary>
/// Coordinates the Crystal Catcher gameplay loop across 1000 progressive levels, countdown, HUD, and end-game transitions.
/// </summary>
public class GameManager : MonoBehaviour
{
    public enum GameState
    {
        Countdown,
        Playing,
        Paused,
        Ended
    }

    [Header("Rules")]
    [SerializeField] private int targetCrystals = 8;
    [SerializeField] private int startLives = 3;
    [SerializeField] private float roundTime = 45f;
    [SerializeField] private int pointsPerCrystal = 10;

    [Header("References")]
    [SerializeField] private HUDController hud;
    [SerializeField] private ItemSpawner spawner;
    [SerializeField] private PlayerController player;
    [SerializeField] private PauseMenu pauseMenu;
    [SerializeField] private GameOverPanel gameOverPanel;
    [SerializeField] private RectTransform gameArea;
    [SerializeField] private TMP_Text countdownText;

    private int currentLevel = 1;
    private int score;
    private int crystals;
    private int lives;
    private float timeRemaining;

    public GameState State { get; private set; } = GameState.Countdown;
    public float RoundTime => roundTime;
    public int TargetCrystals => targetCrystals;
    public int CurrentLevel => currentLevel;

    private void Start()
    {
        currentLevel = LevelProgression.GetCurrentLevel();
        LevelProgression.LevelData cfg = LevelProgression.Evaluate(currentLevel);

        targetCrystals = cfg.TargetCrystals;
        roundTime = cfg.RoundTime;
        pointsPerCrystal = cfg.PointsPerCrystal;

        score = 0;
        crystals = 0;
        lives = startLives;
        timeRemaining = roundTime;

        if (spawner != null)
        {
            spawner.Configure(cfg);
        }

        if (player == null)
        {
            player = FindFirstObjectByType<PlayerController>();
        }
        if (player != null)
        {
            player.SetMoveSpeed(cfg.PlayerSpeed);
        }

        if (hud != null)
        {
            hud.Initialize(currentLevel, cfg.IsRushLevel, targetCrystals, Mathf.CeilToInt(roundTime));
        }

        StartCoroutine(CountdownAndStart());
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (pauseMenu != null && (State == GameState.Playing || State == GameState.Paused))
            {
                pauseMenu.HandleEscape();
            }
        }

        if (State != GameState.Playing) return;

        timeRemaining -= Time.deltaTime;
        if (timeRemaining <= 0f)
        {
            timeRemaining = 0f;
            if (hud != null) hud.SetTime(0);
            EndGame(false, $"Level {currentLevel} · Time's up.");
            return;
        }

        if (hud != null)
        {
            hud.SetTime(Mathf.CeilToInt(timeRemaining));
        }
    }

    public void SetPaused(bool paused)
    {
        if (State == GameState.Ended || State == GameState.Countdown) return;
        State = paused ? GameState.Paused : GameState.Playing;
    }

    public void OnCrystalCaught()
    {
        if (State != GameState.Playing) return;

        score += pointsPerCrystal;
        crystals++;

        if (hud != null)
        {
            hud.SetScore(score);
            hud.SetCrystals(crystals, targetCrystals);
        }

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayCollect();
        }

        if (crystals >= targetCrystals)
        {
            string msg = currentLevel >= LevelProgression.TotalLevels
                ? "You mastered all 1000 levels!"
                : $"You caught all {targetCrystals} crystals. Level {currentLevel + 1} unlocked!";
            EndGame(true, msg);
        }
    }

    public void OnOrbHit()
    {
        if (State != GameState.Playing) return;

        lives = Mathf.Max(0, lives - 1);

        if (hud != null)
        {
            hud.LoseHeart(lives);
        }

        if (gameArea != null)
        {
            gameArea.DOKill();
            Vector3 originalPos = Vector3.zero;
            gameArea.anchoredPosition = originalPos;
            gameArea.DOShakePosition(0.3f, 20f, 18, 90f, false, true).SetLink(gameArea.gameObject);
        }

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayHit();
        }

        if (lives <= 0)
        {
            EndGame(false, $"Level {currentLevel} · You ran out of lives.");
        }
    }

    private IEnumerator CountdownAndStart()
    {
        State = GameState.Countdown;
        string[] steps = { $"LEVEL {currentLevel}", "3", "2", "1", "GO!" };

        if (countdownText != null)
        {
            countdownText.gameObject.SetActive(true);
            for (int i = 0; i < steps.Length; i++)
            {
                countdownText.text = steps[i];
                countdownText.transform.DOKill();
                countdownText.transform.localScale = Vector3.one * 0.4f;
                countdownText.transform.DOScale(Vector3.one, 0.35f)
                    .SetEase(Ease.OutBack)
                    .SetUpdate(true)
                    .SetLink(countdownText.gameObject);

                if (AudioManager.Instance != null)
                {
                    AudioManager.Instance.PlayCountdown();
                }

                yield return new WaitForSecondsRealtime(i == 0 ? 0.85f : 0.65f);
            }
            countdownText.gameObject.SetActive(false);
        }
        else
        {
            yield return new WaitForSecondsRealtime(0.5f);
        }

        State = GameState.Playing;
        if (spawner != null)
        {
            spawner.Begin();
        }
    }

    private void EndGame(bool win, string reason)
    {
        if (State == GameState.Ended) return;
        State = GameState.Ended;

        if (spawner != null)
        {
            spawner.Stop();
        }

        if (gameArea != null)
        {
            FallingItem[] remaining = gameArea.GetComponentsInChildren<FallingItem>();
            for (int i = 0; i < remaining.Length; i++)
            {
                Destroy(remaining[i].gameObject);
            }
        }

        if (win)
        {
            LevelProgression.CompleteLevel(currentLevel);
        }

        int bestScore = PlayerPrefs.GetInt(MainMenu.PrefBestScore, 0);
        if (score > bestScore)
        {
            bestScore = score;
            PlayerPrefs.SetInt(MainMenu.PrefBestScore, bestScore);
            PlayerPrefs.Save();
        }

        if (AudioManager.Instance != null)
        {
            if (win) AudioManager.Instance.PlayWin();
            else AudioManager.Instance.PlayLose();
        }

        StartCoroutine(ShowGameOverAfterDelay(win, reason, score, bestScore));
    }

    private IEnumerator ShowGameOverAfterDelay(bool win, string reason, int finalScore, int bestScore)
    {
        yield return new WaitForSecondsRealtime(0.5f);
        if (gameOverPanel != null)
        {
            gameOverPanel.Show(win, currentLevel, reason, finalScore, bestScore);
        }
    }
}
