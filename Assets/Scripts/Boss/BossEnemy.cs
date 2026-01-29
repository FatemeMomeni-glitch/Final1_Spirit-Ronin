using UnityEngine;

public class BossEnemy : MonoBehaviour, ISlashable
{
    [Header("Boss HP (Hits to kill)")]
    [SerializeField] private int hitsToKill = 3;

    [Header("Debug")]
    [SerializeField] private bool debugLogs = true;

    private int currentHits;
    private bool dead;

    private void OnEnable()
    {
        currentHits = 0;
        dead = false;
    }

    public void OnSlashed(SlashContext ctx)
    {
        if (dead) return;
        if (GameManager.I != null && GameManager.I.IsGameOver) return;

        currentHits++;

        if (debugLogs)
            Debug.Log($"Boss hit {currentHits}/{hitsToKill}");

        if (currentHits >= hitsToKill)
            KillBoss();
    }

    private void KillBoss()
    {
        if (dead) return;
        dead = true;

        if (debugLogs)
            Debug.Log("BOSS KILLED!");

        // ✅ امتیاز یکدست مثل بقیه دشمن‌ها
        GetComponent<ScoreOnDestroy>()?.AwardScore();

        // ✅ اطلاع به اسپاونر (اگر موجود بود)
        BossSpawner.I?.NotifyBossKilled(gameObject);

        Destroy(gameObject);
    }
}
