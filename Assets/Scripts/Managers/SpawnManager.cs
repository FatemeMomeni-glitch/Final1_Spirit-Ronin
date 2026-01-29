using UnityEngine;
using System.Collections;

public class SpawnManager : MonoBehaviour
{
    [Header("Prefabs")]
    [SerializeField] private GameObject armoredEnemyPrefab;
    [SerializeField] private GameObject splitterEnemyPrefab;
    [SerializeField] private GameObject friendlySpiritPrefab;

    [Header("Boss Control")]
    [SerializeField] private BossSpawner bossSpawner; // می‌تونی Drag کنی یا خودش پیدا می‌کنه

    [Header("Spawn Timing")]
    [SerializeField] private float startSpawnInterval = 1.6f;
    [SerializeField] private float minSpawnInterval = 0.55f;
    [SerializeField] private float difficultyRampSeconds = 120f;

    [Header("Spawn Weights")]
    [SerializeField] private float startArmoredChance  = 0.10f;
    [SerializeField] private float endArmoredChance    = 0.45f;

    [SerializeField] private float startSplitterChance = 0.10f;
    [SerializeField] private float endSplitterChance   = 0.40f;

    [SerializeField] private float startFriendlyChance = 0.50f;
    [SerializeField] private float endFriendlyChance   = 0.10f;

    [Header("Spawn At Screen Edges")]
    [SerializeField] private float edgePadding = 0.8f;

    private Coroutine spawnRoutine;
    private float startTime;
    private bool pausedForBoss;

    private void Start()
    {
        startTime = Time.time;

        if (bossSpawner == null)
            bossSpawner = BossSpawner.I != null ? BossSpawner.I : FindObjectOfType<BossSpawner>();

        HookBossEvents();
        StartSpawning();
    }

    private void OnEnable()
    {
        if (GameManager.I != null)
            GameManager.I.OnGameOver += StopSpawning;
    }

    private void OnDisable()
    {
        if (GameManager.I != null)
            GameManager.I.OnGameOver -= StopSpawning;

        UnhookBossEvents();
    }

    private void HookBossEvents()
    {
        if (bossSpawner == null) return;

        bossSpawner.OnBossStateChanged -= HandleBossStateChanged;
        bossSpawner.OnBossStateChanged += HandleBossStateChanged;

        // اگر همین الان باس زنده بود، از اول Pause کن
        pausedForBoss = bossSpawner.BossAlive;
    }

    private void UnhookBossEvents()
    {
        if (bossSpawner == null) return;
        bossSpawner.OnBossStateChanged -= HandleBossStateChanged;
    }

    private void HandleBossStateChanged(bool bossStarted)
    {
        pausedForBoss = bossStarted;

        if (bossStarted)
        {
            // ✅ اسپاون کاملاً متوقف
            StopSpawning();
        }
        else
        {
            // ✅ اسپاون دوباره شروع
            StartSpawning();
        }
    }

    public void StartSpawning()
    {
        if (spawnRoutine != null) StopCoroutine(spawnRoutine);

        // اگر باس زنده است، اسپاون رو شروع نکن
        if (bossSpawner != null && bossSpawner.BossAlive)
        {
            pausedForBoss = true;
            spawnRoutine = null;
            return;
        }

        pausedForBoss = false;
        spawnRoutine = StartCoroutine(SpawnLoop());
    }

    public void StopSpawning()
    {
        if (spawnRoutine != null)
        {
            StopCoroutine(spawnRoutine);
            spawnRoutine = null;
        }
    }

    private IEnumerator SpawnLoop()
    {
        while (true)
        {
            if (GameManager.I != null && GameManager.I.IsGameOver)
                yield break;

            if (pausedForBoss)
            {
                yield return null;
                continue;
            }

            // اگر باس ناگهان زنده شد (ایمنی)
            if (bossSpawner != null && bossSpawner.BossAlive)
            {
                pausedForBoss = true;
                yield return null;
                continue;
            }

            float t = GetDifficulty01();
            float interval = Mathf.Lerp(startSpawnInterval, minSpawnInterval, t);

            SpawnOne(t);

            yield return new WaitForSeconds(interval);
        }
    }

    private void SpawnOne(float difficulty01)
    {
        float armored  = Mathf.Lerp(startArmoredChance,  endArmoredChance,  difficulty01);
        float splitter = Mathf.Lerp(startSplitterChance, endSplitterChance, difficulty01);
        float friendly = Mathf.Lerp(startFriendlyChance, endFriendlyChance, difficulty01);

        float sum = armored + splitter + friendly;
        if (sum <= 0.0001f) return;

        armored  /= sum;
        splitter /= sum;
        friendly /= sum;

        float r = UnityEngine.Random.value;

        GameObject prefab;
        if (r < armored) prefab = armoredEnemyPrefab;
        else if (r < armored + splitter) prefab = splitterEnemyPrefab;
        else prefab = friendlySpiritPrefab;

        if (prefab == null) return;

        Vector2 pos = GetSpawnAtScreenEdge(edgePadding);
        Instantiate(prefab, pos, Quaternion.identity);
    }

    private float GetDifficulty01()
    {
        float elapsed = Time.time - startTime;
        return Mathf.Clamp01(elapsed / difficultyRampSeconds);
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
        else { x = width + padding; y = UnityEngine.Random.Range(-width, width); } // ← اینجا هم رندوم درست

        return (Vector2)cam.transform.position + new Vector2(x, y);
    }
}
