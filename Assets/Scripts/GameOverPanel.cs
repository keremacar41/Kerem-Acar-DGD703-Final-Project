using DG.Tweening;
using TMPro;
using UnityEngine;

/// <summary>
/// Displays the win or game-over result panel with animated score count-up and navigation buttons.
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

    private Tween countTween;

    private void OnDestroy()
    {
        countTween?.Kill();
        if (resultTitle != null) resultTitle.transform.DOKill();
    }

    public void Show(bool win, string reason, int finalScore, int bestScore)
    {
        if (resultTitle != null)
        {
            resultTitle.text = win ? "YOU WIN!" : "GAME OVER";
            resultTitle.color = win ? StarGold : OrbPink;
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
