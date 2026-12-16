using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Full-screen black fade overlay for smooth scene transitions.
/// </summary>
[RequireComponent(typeof(CanvasGroup))]
public class ScreenFader : MonoBehaviour
{
    private static ScreenFader instance;

    [SerializeField] private float fadeInDuration = 0.4f;
    [SerializeField] private float fadeOutDuration = 0.35f;

    private CanvasGroup canvasGroup;
    private bool isTransitioning;

    private void Awake()
    {
        instance = this;
        canvasGroup = GetComponent<CanvasGroup>();
    }

    private void Start()
    {
        if (canvasGroup == null) return;
        canvasGroup.alpha = 1f;
        canvasGroup.blocksRaycasts = true;
        DOTween.To(() => canvasGroup.alpha, a => canvasGroup.alpha = a, 0f, fadeInDuration)
            .SetEase(Ease.OutQuad)
            .SetUpdate(true)
            .SetLink(gameObject)
            .OnComplete(() =>
            {
                if (canvasGroup != null)
                {
                    canvasGroup.blocksRaycasts = false;
                }
            });
    }

    private void OnDestroy()
    {
        if (instance == this) instance = null;
    }

    public static void LoadScene(string sceneName)
    {
        if (instance != null && instance.canvasGroup != null)
        {
            if (instance.isTransitioning) return;
            instance.isTransitioning = true;
            instance.canvasGroup.blocksRaycasts = true;
            DOTween.To(() => instance.canvasGroup.alpha, a => instance.canvasGroup.alpha = a, 1f, instance.fadeOutDuration)
                .SetEase(Ease.InQuad)
                .SetUpdate(true)
                .SetLink(instance.gameObject)
                .OnComplete(() =>
                {
                    Time.timeScale = 1f;
                    DOTween.KillAll();
                    SceneManager.LoadScene(sceneName);
                });
        }
        else
        {
            Time.timeScale = 1f;
            DOTween.KillAll();
            SceneManager.LoadScene(sceneName);
        }
    }
}
