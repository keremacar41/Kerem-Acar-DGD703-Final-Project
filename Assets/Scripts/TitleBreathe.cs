using DG.Tweening;
using UnityEngine;

/// <summary>
/// Gently breathes and sways a title element in a continuous loop.
/// </summary>
public class TitleBreathe : MonoBehaviour
{
    [SerializeField] private float targetScale = 1.06f;
    [SerializeField] private float scaleDuration = 1.6f;
    [SerializeField] private float tiltAngle = 2f;
    [SerializeField] private float tiltDuration = 2.4f;

    private void Start()
    {
        Vector3 baseScale = transform.localScale;
        transform.DOScale(baseScale * targetScale, scaleDuration)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo)
            .SetUpdate(true)
            .SetLink(gameObject);

        transform.localRotation = Quaternion.Euler(0f, 0f, -tiltAngle);
        transform.DORotate(new Vector3(0f, 0f, tiltAngle), tiltDuration)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo)
            .SetUpdate(true)
            .SetLink(gameObject);
    }

    private void OnDestroy()
    {
        transform.DOKill();
    }
}
