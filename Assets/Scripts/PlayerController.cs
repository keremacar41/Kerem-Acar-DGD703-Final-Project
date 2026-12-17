using DG.Tweening;
using UnityEngine;

/// <summary>
/// Moves the crystal catcher left and right inside the game area bounds during active play.
/// </summary>
public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 1100f;
    [SerializeField] private RectTransform gameArea;
    [SerializeField] private GameManager gameManager;

    private RectTransform rectTransform;
    private float lastDirection;

    public RectTransform RectTransform => rectTransform != null ? rectTransform : (rectTransform = GetComponent<RectTransform>());

    public void SetMoveSpeed(float speed)
    {
        moveSpeed = Mathf.Max(200f, speed);
    }

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        if (gameManager == null)
        {
            gameManager = FindFirstObjectByType<GameManager>();
        }
    }

    private void OnDestroy()
    {
        if (rectTransform != null) rectTransform.DOKill();
    }

    private void Update()
    {
        if (gameManager != null && gameManager.State != GameManager.GameState.Playing) return;
        if (rectTransform == null || gameArea == null) return;

        float input = Input.GetAxisRaw("Horizontal");
        if (Mathf.Abs(input) > 0.01f)
        {
            if (Mathf.Sign(input) != Mathf.Sign(lastDirection) && Mathf.Abs(lastDirection) > 0.01f)
            {
                rectTransform.DOKill();
                rectTransform.localScale = Vector3.one;
                rectTransform.DOPunchScale(new Vector3(0.12f, -0.08f, 0f), 0.2f, 4, 0.5f).SetLink(gameObject);
            }
            lastDirection = input;
        }
        else
        {
            lastDirection = 0f;
        }

        Vector2 pos = rectTransform.anchoredPosition;
        pos.x += input * moveSpeed * Time.deltaTime;

        float halfArea = gameArea.rect.width * 0.5f;
        float halfPlayer = rectTransform.rect.width * 0.5f;
        float limit = Mathf.Max(0f, halfArea - halfPlayer - 24f);
        pos.x = Mathf.Clamp(pos.x, -limit, limit);

        rectTransform.anchoredPosition = pos;
    }
}
