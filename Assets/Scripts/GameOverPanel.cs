using DG.Tweening;
using TMPro;
using UnityEngine;

/// <summary>
/// Displays the win or game-over result panel with Next Level / Retry support and animated score count-up.
/// </summary>
public class GameOverPanel : MonoBehaviour
{
    private static readonly Color StarGold = new Color32(255, 201, 74, 255);
    private static readonly Color OrbPink = new Color32(255, 93, 143, 255);

    [SerializeField] private PanelAnimator panelAnimator;
    [SerializeField] private TMP_Text resultTitle;
    [SerializeField] private TMP_Text resultSubtitle;
    [SerializeField] private TMP_Text finalScoreText;
    [SerializeField] private TMP_Text bestScoreText;
    [SerializeField] private TMP_Text primaryButtonLabel;

    private Tween countTween;

    private void OnDestroy()
    {
        countTween?.Kill();
        if (resultTitle != null) resultTitle.transform.DOKill();
    }

    public void Show(bool win, int completedLevel, string reason, int finalScore, int bestScore)
    {
        if (resultTitle != null)
        {
            if (win)
            {
                resultTitle.text = completedLevel >= LevelProgression.TotalLevels
                    ? "ALL 1000 CLEAR!"
                    : $"LEVEL {completedLevel} CLEAR!";
                resultTitle.color = StarGold;
            }
            else
            {
                resultTitle.text = "GAME OVER";
                resultTitle.color = OrbPink;
            }
        }

        if (primaryButtonLabel != null)
        {
            if (win)
            {
                primaryButtonLabel.text = completedLevel >= LevelProgression.TotalLevels ? "REPLAY" : "NEXT LEVEL";
            }
            else
            {
                primaryButtonLabel.text = "RETRY";
            }
        }

        if (resultSubtitle != null)
        {
            resultSubtitle.text = reason;
        }

        if (bestScoreText != null)
        {
            bestScoreText.text = $"Best: {bestScore}";
        }

        if (finalScoreText != null)
        {
            finalScoreText.text = "Score: 0";
        }

        if (panelAnimator != null)
        {
            panelAnimator.Show();
        }
        else
        {
            gameObject.SetActive(true);
        }

        if (resultTitle != null)
        {
            resultTitle.transform.DOKill();
            resultTitle.transform.DOPunchScale(Vector3.one * 0.16f, 0.45f, 6, 0.7f)
                .SetDelay(0.15f)
                .SetUpdate(true)
                .SetLink(resultTitle.gameObject);
        }

        countTween?.Kill();
        int shown = 0;
        countTween = DOTween.To(() => shown, val =>
            {
                shown = val;
                if (finalScoreText != null)
                {
                    finalScoreText.text = $"Score: {shown}";
                }
            }, finalScore, 0.8f)
            .SetEase(Ease.OutQuad)
            .SetUpdate(true)
            .SetLink(gameObject);
    }

    public void OnRestartClicked()
    {
        ScreenFader.LoadScene("Game");
    }

    public void OnMainMenuClicked()
    {
        ScreenFader.LoadScene("MainMenu");
    }
}
