using UnityEngine;
using System.Collections;

public class ArmoredDirectionalEnemy : EnemyBase
{
    [Header("Directional Armor")]
    public Transform arrowVisual;

    [Tooltip("How strict the direction match is. 0.8 = سخت‌تر، 0.6 = راحت‌تر")]
    [Range(-1f, 1f)] public float dotThreshold = 0.8f;

    public bool randomizeOnStart = true;

    [Header("Arrow Sprite Fix")]
    [Tooltip("اگر مثلث شما وقتی Rotation=0 رو به بالا است، این را روی -90 بگذارید.")]
    public float arrowAngleOffset = -90f;

    [Header("Fix Swipe Direction")]
    public bool invertSwipeDir = false;

    [Header("Polish")]
    public float blockShakeAmount = 0.08f;
    public float blockShakeTime = 0.06f;

    [Header("Debug")]
    public bool debugLogs = true;

    private Vector2 weakDir = Vector2.right;
    private Vector3 originalLocalPos;

    private void Awake()
    {
        originalLocalPos = transform.localPosition;
    }

    private void Start()
    {
        if (randomizeOnStart)
        {
            int r = UnityEngine.Random.Range(0, 4);
            weakDir = (r == 0) ? Vector2.right :
                      (r == 1) ? Vector2.left  :
                      (r == 2) ? Vector2.up    :
                                 Vector2.down;
        }

        UpdateArrow();
    }

    public override void OnSlashed(SwipeData data)
    {
        if (dead) return;
        if (GameManager.I != null && GameManager.I.IsGameOver) return;

        // ✅ جهت را از خود Screen swipe حساب می‌کنیم (قطعی و بدون دردسر دوربین)
        Vector2 d = data.endPos - data.startPos;
        if (invertSwipeDir) d = -d;

        if (d.sqrMagnitude < 10f) // اگر خیلی کوتاه بود
        {
            if (debugLogs) Debug.Log("[ArmoredDirectionalEnemy] swipe too small => BLOCK");
            DoBlock();
            return;
        }

        d.Normalize();

        // ✅ weakDir هم یکی از 4 جهت اصلی است (right/left/up/down)
        float dot = Vector2.Dot(d, weakDir);

        if (debugLogs)
        {
            Debug.Log($"[ArmoredDirectionalEnemy] swipeDir={d} weakDir={weakDir} dot={dot} th={dotThreshold}");
        }

        if (dot >= dotThreshold)
        {
            // ✅ فقط اینجا امتیاز بده
            var score = GetComponent<ScoreOnDestroy>();
            if (score != null) score.AwardScore();
            else Debug.LogWarning("[ArmoredDirectionalEnemy] ScoreOnDestroy missing on this prefab => no score!");

            VFXManager.I?.SpawnHit(transform.position);
            AudioManager.I?.Play(AudioManager.I.hit);

            Die(); // فقط در جهت درست
        }
        else
        {
            DoBlock();
        }
    }

    private void DoBlock()
    {
        VFXManager.I?.SpawnBlock(transform.position);
        AudioManager.I?.Play(AudioManager.I.block);

        StopAllCoroutines();
        StartCoroutine(BlockShake());
    }

    private IEnumerator BlockShake()
    {
        float t = 0f;
        while (t < blockShakeTime)
        {
            t += Time.deltaTime;
            Vector2 offset = UnityEngine.Random.insideUnitCircle * blockShakeAmount;
            transform.localPosition = originalLocalPos + (Vector3)offset;
            yield return null;
        }
        transform.localPosition = originalLocalPos;
    }

    private void UpdateArrow()
    {
        if (arrowVisual == null) return;

        float angle = Mathf.Atan2(weakDir.y, weakDir.x) * Mathf.Rad2Deg;

        // ✅ offset برای اینکه triangle واقعاً درست دیده شود
        arrowVisual.localRotation = Quaternion.Euler(0f, 0f, angle + arrowAngleOffset);
    }
}
