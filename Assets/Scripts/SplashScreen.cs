using System.Collections;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Animates the splash logo and loading bar, then transitions automatically to MainMenu.
/// </summary>
public class SplashScreen : MonoBehaviour
{
    [SerializeField] private Image barFill;
    [SerializeField] private TMP_Text percentText;
    [SerializeField] private RectTransform logo;
    [SerializeField] private RectTransform loadingBar;
    [SerializeField] private float logoIntroDuration = 0.6f;
    [SerializeField] private float fillDuration = 2.2f;
    [SerializeField] private float endDelay = 0.4f;

    private IEnumerator Start()
    {
        if (barFill != null)
        {
            barFill.fillAmount = 0f;
        }
        if (percentText != null)
        {
            percentText.text = "Loading 0%";
        }

        if (logo != null)
        {
            logo.localScale = Vector3.zero;
            logo.DOScale(Vector3.one, logoIntroDuration)
                .SetEase(Ease.OutBack)
                .SetUpdate(true)
                .SetLink(gameObject);
        }

        yield return new WaitForSecondsRealtime(0.2f);

        float progress = 0f;
        Tween fillTween = DOTween.To(() => progress, value =>
            {
                progress = value;
                if (barFill != null) barFill.fillAmount = progress;
                if (percentText != null) percentText.text = $"Loading {Mathf.RoundToInt(progress * 100f)}%";
            }, 1f, fillDuration)
            .SetEase(Ease.InOutQuad)
            .SetUpdate(true)
            .SetLink(gameObject);

        yield return fillTween.WaitForCompletion();

        if (logo != null)
        {
            logo.DOPunchScale(Vector3.one * 0.12f, 0.35f, 6, 0.7f).SetUpdate(true).SetLink(gameObject);
        }
        if (loadingBar != null)
        {
            loadingBar.DOPunchScale(Vector3.one * 0.08f, 0.3f, 6, 0.7f).SetUpdate(true).SetLink(gameObject);
        }

        yield return new WaitForSecondsRealtime(endDelay);
        ScreenFader.LoadScene("MainMenu");
    }
}
