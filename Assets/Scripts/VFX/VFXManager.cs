using UnityEngine;

public class VFXManager : MonoBehaviour
{
    public static VFXManager I { get; private set; }

    [Header("Prefabs")]
    [SerializeField] private GameObject hitVfxPrefab;
    [SerializeField] private GameObject blockVfxPrefab;
    [SerializeField] private GameObject trailPrefab;

    private void Awake()
    {
        if (I != null && I != this) { Destroy(gameObject); return; }
        I = this;
    }

    public void SpawnHit(Vector2 pos)
    {
        if (hitVfxPrefab == null) return;
        Instantiate(hitVfxPrefab, pos, Quaternion.identity);
    }

    public void SpawnBlock(Vector2 pos)
    {
        if (blockVfxPrefab == null) return;
        Instantiate(blockVfxPrefab, pos, Quaternion.identity);
    }

    // Trail یکبار برای هر Swipe ساخته می‌شود و بعد خودش نابود می‌شود
    public void SpawnTrail(Vector2 start, Vector2 end, float life = 0.15f)
    {
        if (trailPrefab == null) return;

        var go = Instantiate(trailPrefab, start, Quaternion.identity);

        // با LineRenderer ساده بین start و end خط می‌کشیم (یا با TrailRenderer حرکت می‌دیم)
        // روش ساده: دو فریم حرکت:
        StartCoroutine(MoveAndDie(go.transform, start, end, life));
    }

    private System.Collections.IEnumerator MoveAndDie(Transform t, Vector2 a, Vector2 b, float life)
    {
        float half = life * 0.5f;

        t.position = a;
        yield return null; // یک فریم

        t.position = b;
        yield return new WaitForSeconds(half);

        if (t != null) Destroy(t.gameObject);
    }
}
