using UnityEngine;
using System;
using System.Collections;

public class BossSpawner : MonoBehaviour
{
    public static BossSpawner I { get; private set; }

    public bool BossAlive => currentBoss != null;

    // ✅ رویداد برای Pause/Resume بقیه اسپاونرها
    public event Action<bool> OnBossStateChanged; // true = boss started, false = boss ended

    [Header("Boss Settings")]
    [SerializeField] private GameObject bossPrefab;
    [SerializeField] private float edgePadding = 1.2f;

    [Header("Spawn Rule")]
    [Tooltip("Boss spawns at 10, 20, 30, ...")]
    [SerializeField] private int scoreStep = 10;

    private int nextBossScore = 10;
    private GameObject currentBoss;

    private void Awake()
    {
        if (I != null && I != this)
        {
            Destroy(gameObject);
            return;
        }
        I = this;
    }

    private void OnEnable()
    {
        StartCoroutine(SubscribeWhenReady());
    }

    private void OnDisable()
    {
        if (ScoreManager.I != null)
            ScoreManager.I.OnScoreChanged -= OnScoreChanged;
    }

    private IEnumerator SubscribeWhenReady()
    {
        while (ScoreManager.I == null)
            yield return null;

        ScoreManager.I.OnScoreChanged -= OnScoreChanged;
        ScoreManager.I.OnScoreChanged += OnScoreChanged;

        OnScoreChanged(ScoreManager.I.Score);
    }

    private void OnScoreChanged(int score)
    {
        if (currentBoss != null) return;
        if (score < nextBossScore) return;

        SpawnBossFromEdge(nextBossScore);
        nextBossScore += scoreStep;
    }

    private void SpawnBossFromEdge(int atScore)
    {
        if (bossPrefab == null)
        {
            Debug.LogError("BossSpawner: bossPrefab is NOT assigned!");
            return;
        }

        Vector2 spawnPos = GetSpawnAtScreenEdge(edgePadding);
        currentBoss = Instantiate(bossPrefab, spawnPos, Quaternion.identity);

        Debug.Log($"BOSS SPAWNED at score {atScore} (next at {nextBossScore})");

        // ✅ بگو فاز باس شروع شد
        OnBossStateChanged?.Invoke(true);
    }

    private Vector2 GetSpawnAtScreenEdge(float padding)
    {
        var cam = Camera.main;
        if (cam == null) return Vector2.zero;

        float height = cam.orthographicSize;
        float width = height * cam.aspect;

        int side = UnityEngine.Random.Range(0, 4);
        float x, y;

        if (side == 0) { x = UnityEngine.Random.Range(-width, width); y = height + padding; }
        else if (side == 1) { x = UnityEngine.Random.Range(-width, width); y = -height - padding; }
        else if (side == 2) { x = -width - padding; y = UnityEngine.Random.Range(-height, height); }
        else { x = width + padding; y = UnityEngine.Random.Range(-height, height); }

        return (Vector2)cam.transform.position + new Vector2(x, y);
    }

    public void NotifyBossKilled(GameObject boss)
    {
        if (currentBoss != boss) return;

        currentBoss = null;
        Debug.Log("BossSpawner: Boss killed -> spawning resumes.");

        // ✅ بگو فاز باس تمام شد
        OnBossStateChanged?.Invoke(false);

        // ✅ اگر امتیاز از threshold رد شده بود، باس بعدی رو هم چک کن
        if (ScoreManager.I != null)
            OnScoreChanged(ScoreManager.I.Score);
    }
}
