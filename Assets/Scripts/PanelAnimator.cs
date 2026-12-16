using System;
using DG.Tweening;
using UnityEngine;

/// <summary>
/// Animates modal panels in and out with CanvasGroup alpha and Window scale using DOTween.
/// </summary>
[RequireComponent(typeof(CanvasGroup))]
public class PanelAnimator : MonoBehaviour
{
    [SerializeField] private RectTransform window;
    [SerializeField] private float showDuration = 0.25f;
    [SerializeField] private float hideDuration = 0.2f;

    private CanvasGroup canvasGroup;
    private Tween activeTween;

    public bool IsOpen => gameObject.activeSelf && (canvasGroup == null || canvasGroup.interactable);

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
    }

    private void OnDestroy()
    {
        activeTween?.Kill();
        if (window != null) window.DOKill();
    }

    public void Show()
    {
        if (canvasGroup == null) canvasGroup = GetComponent<CanvasGroup>();

        activeTween?.Kill();
        if (window != null) window.DOKill();

        gameObject.SetActive(true);
        canvasGroup.alpha = 0f;
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;

        if (window != null)
        {
            window.localScale = Vector3.one * 0.85f;
        }

        Sequence seq = DOTween.Sequence().SetUpdate(true).SetLink(gameObject);
        seq.Join(DOTween.To(() => canvasGroup.alpha, a => canvasGroup.alpha = a, 1f, showDuration).SetEase(Ease.OutQuad));
        if (window != null)
        {
            seq.Join(window.DOScale(Vector3.one, showDuration).SetEase(Ease.OutBack));
        }
        activeTween = seq;
    }

    public void Hide(Action onDone = null)
    {
        if (canvasGroup == null) canvasGroup = GetComponent<CanvasGroup>();

        if (!gameObject.activeSelf)
        {
            onDone?.Invoke();
            return;
        }

        activeTween?.Kill();
        if (window != null) window.DOKill();

        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;

        Sequence seq = DOTween.Sequence().SetUpdate(true).SetLink(gameObject);
        seq.Join(DOTween.To(() => canvasGroup.alpha, a => canvasGroup.alpha = a, 0f, hideDuration).SetEase(Ease.InQuad));
        if (window != null)
        {
            seq.Join(window.DOScale(Vector3.one * 0.9f, hideDuration).SetEase(Ease.InQuad));
        }
        seq.OnComplete(() =>
        {
            gameObject.SetActive(false);
            onDone?.Invoke();
        });
        activeTween = seq;
    }
}
