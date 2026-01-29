using UnityEngine;

public class SplitterEnemy : EnemyBase
{
    [Header("Stages")]
    public int stage = 2;                 // 2 بزرگ، 1 متوسط، 0 کوچک(نمایشی)
    public SplitterEnemy nextEnemyPrefab; // برای stage=2 و stage=1 (دشمن مرحله بعد)

    [Header("Small Visual (Stage 0 Debris)")]
    public GameObject smallVisualPrefab;  // prefab کوچیکِ نمایشی که فقط می‌افته
    public int smallCount = 2;
    public float smallLifeTime = 2.5f;
    public float smallRandomForce = 2.5f;

    [Header("Spawn/Push")]
    public float spawnOffset = 0.3f;
    public float pushForce = 2f;

    [Header("Safety")]
    public float invulnTimeOnSpawn = 0.1f;

    private float invulnUntil;

    private void OnEnable()
    {
        // مهم: برای آبجکت‌های Instantiate شده هم کار کنه
        invulnUntil = Time.time + invulnTimeOnSpawn;
    }

    public override void OnSlashed(SwipeData data)
    {
        if (dead) return;
        if (Time.time < invulnUntil) return;

        if (stage == 2)
        {
            // بزرگ => دو متوسط (بدون امتیاز)
            SpawnTwoNextEnemies(data, awardScoreNow: false);
        }
        else if (stage == 1)
        {
            // متوسط => امتیاز بده + دو کوچیک نمایشی تولید کن
            GetComponent<ScoreOnDestroy>()?.AwardScore();

            SpawnSmallVisuals();

            // متوسط حذف میشه
            dead = true;
            Destroy(gameObject);
        }
        else
        {
            // stage==0 اگر اشتباهاً روی دشمنی تنظیم شد:
            // فقط حذف کن (امتیاز نداره)
            dead = true;
            Destroy(gameObject);
        }
    }

    public override void OnTapped(Vector2 screenPos)
    {
        // Tap هیچ کاری نکند
    }

    private void SpawnTwoNextEnemies(SwipeData data, bool awardScoreNow)
    {
        if (nextEnemyPrefab == null)
        {
            // اگر prefab تنظیم نشده بود، برای جلوگیری از "هیچی نشدن":
            dead = true;
            Destroy(gameObject);
            return;
        }

        if (awardScoreNow)
            GetComponent<ScoreOnDestroy>()?.AwardScore();

        Vector2 dir = data.direction;
        if (dir.sqrMagnitude < 0.0001f) dir = Vector2.right;
        dir.Normalize();

        Vector2 perp = new Vector2(-dir.y, dir.x);

        Vector3 p = transform.position;
        Vector3 p1 = p + (Vector3)(perp * spawnOffset);
        Vector3 p2 = p - (Vector3)(perp * spawnOffset);

        var a = Instantiate(nextEnemyPrefab, p1, Quaternion.identity);
        var b = Instantiate(nextEnemyPrefab, p2, Quaternion.identity);

        // مرحله بعدی
        a.stage = stage - 1; // 2->1
        b.stage = stage - 1;

        Push(a.gameObject, perp);
        Push(b.gameObject, -perp);

        dead = true;
        Destroy(gameObject);
    }

    private void SpawnSmallVisuals()
    {
        if (smallVisualPrefab == null || smallCount <= 0) return;

        for (int i = 0; i < smallCount; i++)
        {
            var v = Instantiate(smallVisualPrefab, transform.position, Quaternion.identity);

            var rb = v.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                Vector2 rand = Random.insideUnitCircle.normalized;
                rb.AddForce(rand * smallRandomForce, ForceMode2D.Impulse);
            }

            Destroy(v, smallLifeTime);
        }
    }

    private void Push(GameObject go, Vector2 dir)
    {
        var rb = go.GetComponent<Rigidbody2D>();
        if (rb != null)
            rb.AddForce(dir.normalized * pushForce, ForceMode2D.Impulse);
    }
}
