using System.Collections;
using UnityEngine;

/// <summary>
/// Spawns crystals and shadow orbs across the top of the game area using the active level's difficulty settings.
/// </summary>
public class ItemSpawner : MonoBehaviour
{
    [SerializeField] private FallingItem crystalPrefab;
    [SerializeField] private FallingItem orbPrefab;
    [SerializeField] private RectTransform spawnParent;
    [SerializeField] private PlayerController playerController;
    [SerializeField] private GameManager gameManager;

    [Header("Pacing")]
    [SerializeField] private float startInterval = 0.9f;
    [SerializeField] private float endInterval = 0.45f;
    [SerializeField] private float startSpeed = 350f;
    [SerializeField] private float endSpeed = 650f;
    [SerializeField, Range(0f, 1f)] private float orbChance = 0.3f;

    private float swayAmplitude;
    private float swayFrequency;
    private Coroutine spawnRoutine;
    private float elapsed;

    public void Configure(LevelProgression.LevelData data)
    {
        startInterval = data.StartInterval;
        endInterval = data.EndInterval;
        startSpeed = data.StartSpeed;
        endSpeed = data.EndSpeed;
        orbChance = data.OrbChance;
        swayAmplitude = data.SwayAmplitude;
        swayFrequency = data.SwayFrequency;
    }

    public void Begin()
    {
        Stop();
        elapsed = 0f;
        spawnRoutine = StartCoroutine(SpawnLoop());
    }

    public void Stop()
    {
        if (spawnRoutine != null)
        {
            StopCoroutine(spawnRoutine);
            spawnRoutine = null;
        }
    }

    private IEnumerator SpawnLoop()
    {
        float roundTime = gameManager != null ? Mathf.Max(1f, gameManager.RoundTime) : 60f;

        while (gameManager == null || gameManager.State != GameManager.GameState.Ended)
        {
            if (gameManager != null && gameManager.State == GameManager.GameState.Paused)
            {
                yield return null;
                continue;
            }

            float t = Mathf.Clamp01(elapsed / roundTime);
            float interval = Mathf.Lerp(startInterval, endInterval, t);
            float speed = Mathf.Lerp(startSpeed, endSpeed, t);

            SpawnOne(speed);

            float waited = 0f;
            while (waited < interval)
            {
                if (gameManager == null || gameManager.State == GameManager.GameState.Playing)
                {
                    waited += Time.deltaTime;
                    elapsed += Time.deltaTime;
                }
                else if (gameManager != null && gameManager.State == GameManager.GameState.Ended)
                {
                    yield break;
                }
                yield return null;
            }
        }
    }

    private void SpawnOne(float speed)
    {
        if (spawnParent == null) return;

        bool spawnOrb = orbPrefab != null && Random.value < orbChance;
        FallingItem prefab = spawnOrb ? orbPrefab : crystalPrefab;
        if (prefab == null) return;

        FallingItem item = Instantiate(prefab, spawnParent);
        RectTransform rt = item.GetComponent<RectTransform>();
        if (rt != null)
        {
            float halfW = Mathf.Max(100f, spawnParent.rect.width * 0.5f - 90f);
            float x = Random.Range(-halfW, halfW);
            float y = spawnParent.rect.height * 0.5f + 80f;
            rt.anchoredPosition = new Vector2(x, y);
        }

        RectTransform playerRt = playerController != null ? playerController.RectTransform : null;
        item.Initialize(
            spawnOrb ? FallingItem.ItemType.Orb : FallingItem.ItemType.Crystal,
            speed,
            spawnParent,
            playerRt,
            gameManager,
            swayAmplitude,
            swayFrequency);
    }
}
