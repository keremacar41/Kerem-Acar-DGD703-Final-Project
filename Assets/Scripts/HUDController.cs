using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Updates the in-game HUD elements (level badge, score, crystal count, timer, and hearts) with DOTween juice.
/// </summary>
public class HUDController : MonoBehaviour
{
    private static readonly Color MoonWhite = new Color32(245, 243, 255, 255);
    private static readonly Color StarGold = new Color32(255, 201, 74, 255);
    private static readonly Color OrbPink = new Color32(255, 93, 143, 255);
    private static readonly Color DimHeart = new Color32(75, 65, 115, 140);

    [SerializeField] private TMP_Text levelLabelText;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text crystalsText;
    [SerializeField] private TMP_Text timeText;
    [SerializeField] private Image[] hearts;
    [SerializeField] private RectTransform scoreGroup;
    [SerializeField] private Button pauseButton;

    private bool timerPulsing;
    private int lastShownSeconds = -1;

    private void OnDestroy()
    {
        if (scoreGroup != null) scoreGroup.DOKill();
        if (timeText != null) timeText.transform.DOKill();
        if (hearts != null)
        {
            for (int i = 0; i < hearts.Length; i++)
            {
                if (hearts[i] != null) hearts[i].transform.DOKill();
            }
        }
    }

    public void Initialize(int level, bool isRush, int targetCrystals, int startSeconds)
    {
        if (levelLabelText != null)
        {
            levelLabelText.text = isRush ? $"RUSH LVL {level} · TIME" : $"LEVEL {level} · TIME";
            levelLabelText.color = isRush ? StarGold : MoonWhite;
        }
        SetScore(0, false);
        SetCrystals(0, targetCrystals);
        SetTime(startSeconds);
    }

    public void SetScore(int score, bool punch = true)
    {
        if (scoreText != null)
        {
            scoreText.text = $"Score {score}";
        }

        if (punch && scoreGroup != null)
        {
            scoreGroup.DOKill();
            scoreGroup.localScale = Vector3.one;
            scoreGroup.DOPunchScale(Vector3.one * 0.25f, 0.3f, 6, 0.7f).SetLink(scoreGroup.gameObject);
        }
    }

    public void SetCrystals(int current, int target)
    {
        if (crystalsText != null)
        {
            crystalsText.text = $"{current} / {target}";
        }
    }

    public void SetTime(int seconds)
    {
        if (seconds == lastShownSeconds) return;
        lastShownSeconds = seconds;

        if (timeText == null) return;
        timeText.text = seconds.ToString();

        if (seconds <= 10 && seconds > 0)
        {
            timeText.color = OrbPink;
            if (!timerPulsing)
            {
                timerPulsing = true;
                timeText.transform.DOKill();
                timeText.transform.localScale = Vector3.one;
                timeText.transform.DOScale(Vector3.one * 1.15f, 0.4f)
                    .SetEase(Ease.InOutSine)
                    .SetLoops(-1, LoopType.Yoyo)
                    .SetLink(timeText.gameObject);
            }
        }
        else if (seconds <= 0)
        {
            timeText.color = OrbPink;
            if (timerPulsing)
            {
                timerPulsing = false;
                timeText.transform.DOKill();
                timeText.transform.localScale = Vector3.one;
            }
        }
        else
        {
            timeText.color = MoonWhite;
        }
    }

    public void LoseHeart(int remainingLives)
    {
        if (hearts == null || remainingLives < 0 || remainingLives >= hearts.Length) return;

        Image heart = hearts[remainingLives];
        if (heart == null) return;

        heart.transform.DOKill();
        Sequence seq = DOTween.Sequence().SetLink(heart.gameObject);
        seq.Append(heart.transform.DOPunchScale(Vector3.one * 0.25f, 0.2f, 6, 0.7f));
        seq.Append(heart.transform.DOScale(Vector3.one * 0.75f, 0.2f).SetEase(Ease.InBack));
        seq.Join(DOTween.To(() => heart.color, c => heart.color = c, DimHeart, 0.2f));
    }
}
