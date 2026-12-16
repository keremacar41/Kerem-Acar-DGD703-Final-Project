using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Moves falling crystals and shadow orbs downward and handles catch/hit detection against the player.
/// </summary>
public class FallingItem : MonoBehaviour
{
    public enum ItemType
    {
        Crystal,
        Orb
    }

    [SerializeField] private ItemType itemType = ItemType.Crystal;
    [SerializeField] private float rotateSpeed = 70f;

    private RectTransform rectTransform;
    private RectTransform playerRect;
    private RectTransform gameArea;
    private GameManager gameManager;
    private Image itemImage;
    private float fallSpeed = 400f;
    private bool consumed;

    private readonly Vector3[] itemCorners = new Vector3[4];
    private readonly Vector3[] playerCorners = new Vector3[4];

    public ItemType Type => itemType;

    public void Initialize(ItemType type, float speed, RectTransform area, RectTransform player, GameManager manager)
    {
        itemType = type;
        fallSpeed = speed;
        gameArea = area;
        playerRect = player;
        gameManager = manager;
    }

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        itemImage = GetComponent<Image>();
    }

    private void Start()
    {
        if (rectTransform != null)
        {
            rectTransform.localScale = Vector3.zero;
            rectTransform.DOScale(Vector3.one, 0.25f)
                .SetEase(Ease.OutBack)
                .SetLink(gameObject);
        }
    }

    private void OnDestroy()
    {
        if (rectTransform != null) rectTransform.DOKill();
        if (itemImage != null) DOTween.Kill(itemImage);
    }

    private void Update()
    {
        if (consumed) return;
        if (gameManager != null && gameManager.State != GameManager.GameState.Playing) return;
        if (rectTransform == null || gameArea == null) return;

        Vector2 pos = rectTransform.anchoredPosition;
        pos.y -= fallSpeed * Time.deltaTime;
        rectTransform.anchoredPosition = pos;

        if (itemType == ItemType.Crystal)
        {
            rectTransform.Rotate(0f, 0f, rotateSpeed * Time.deltaTime);
        }

        if (playerRect != null && OverlapsPlayer())
        {
            HandleHitPlayer();
            return;
        }

        float bottomBound = -gameArea.rect.height * 0.5f - 100f;
        if (pos.y < bottomBound)
        {
            Destroy(gameObject);
        }
    }

    private bool OverlapsPlayer()
    {
        float itemShrink = itemType == ItemType.Crystal ? 0.05f : 0.25f;
        Rect itemBounds = GetShrunkWorldRect(rectTransform, itemCorners, itemShrink);
        Rect playerBounds = GetShrunkWorldRect(playerRect, playerCorners, 0.08f);
        return itemBounds.Overlaps(playerBounds);
    }

    private static Rect GetShrunkWorldRect(RectTransform rt, Vector3[] corners, float shrinkRatio)
    {
        rt.GetWorldCorners(corners);
        float minX = corners[0].x;
        float minY = corners[0].y;
        float maxX = corners[0].x;
        float maxY = corners[0].y;
        for (int i = 1; i < 4; i++)
        {
            if (corners[i].x < minX) minX = corners[i].x;
            if (corners[i].y < minY) minY = corners[i].y;
            if (corners[i].x > maxX) maxX = corners[i].x;
            if (corners[i].y > maxY) maxY = corners[i].y;
        }

        float width = maxX - minX;
        float height = maxY - minY;
        float insetX = width * shrinkRatio * 0.5f;
        float insetY = height * shrinkRatio * 0.5f;
        return Rect.MinMaxRect(minX + insetX, minY + insetY, maxX - insetX, maxY - insetY);
    }

    private void HandleHitPlayer()
    {
        consumed = true;
        if (gameManager != null)
        {
            if (itemType == ItemType.Crystal) gameManager.OnCrystalCaught();
            else gameManager.OnOrbHit();
        }

        if (itemType == ItemType.Crystal && rectTransform != null)
        {
            rectTransform.DOKill();
            Sequence seq = DOTween.Sequence().SetLink(gameObject);
            seq.Join(rectTransform.DOScale(Vector3.one * 1.4f, 0.18f).SetEase(Ease.OutQuad));
            if (itemImage != null)
            {
                Color c = itemImage.color;
                seq.Join(DOTween.To(() => itemImage.color, x => itemImage.color = x, new Color(c.r, c.g, c.b, 0f), 0.18f));
            }
            seq.OnComplete(() => Destroy(gameObject));
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
