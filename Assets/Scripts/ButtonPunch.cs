using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Adds hover grow and click punch DOTween feedback plus click SFX to any UI Button.
/// </summary>
[RequireComponent(typeof(Button))]
public class ButtonPunch : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private float hoverScale = 1.05f;
    [SerializeField] private float hoverDuration = 0.15f;
    [SerializeField] private float punchStrength = 0.18f;
    [SerializeField] private float punchDuration = 0.35f;

    private Button button;
    private Vector3 baseScale = Vector3.one;

    private void Awake()
    {
        button = GetComponent<Button>();
        baseScale = transform.localScale;
        button.onClick.AddListener(HandleClick);
    }

    private void OnDestroy()
    {
        transform.DOKill();
        if (button != null)
        {
            button.onClick.RemoveListener(HandleClick);
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (button != null && !button.interactable) return;
        transform.DOKill();
        transform.DOScale(baseScale * hoverScale, hoverDuration)
            .SetEase(Ease.OutQuad)
            .SetUpdate(true)
            .SetLink(gameObject);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        transform.DOKill();
        transform.DOScale(baseScale, hoverDuration)
            .SetEase(Ease.OutQuad)
            .SetUpdate(true)
            .SetLink(gameObject);
    }

    private void HandleClick()
    {
        transform.DOKill();
        transform.localScale = baseScale;
        transform.DOPunchScale(Vector3.one * punchStrength, punchDuration, 8, 0.8f)
            .SetUpdate(true)
            .SetLink(gameObject);

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayClick();
        }
    }
}
