using UnityEngine;
using System.Collections.Generic;

public class CombatManager : MonoBehaviour
{
    [Header("Hit what layers? (Tick Enemy + Friendly)")]
    [SerializeField] private LayerMask slashMask;

    private Camera cam;

    private void Awake()
    {
        cam = Camera.main;
        if (cam == null) Debug.LogError("CombatManager: MainCamera not found!");
    }

    private void OnEnable()  => InputManager.OnSwipe += HandleSwipe;
    private void OnDisable() => InputManager.OnSwipe -= HandleSwipe;

    private void HandleSwipe(SwipeData swipe)
    {
        if (GameManager.I != null && GameManager.I.IsGameOver) return;
        if (cam == null) return;

        Vector3 a3 = cam.ScreenToWorldPoint(new Vector3(swipe.startPos.x, swipe.startPos.y, 0f));
        Vector3 b3 = cam.ScreenToWorldPoint(new Vector3(swipe.endPos.x,   swipe.endPos.y,   0f));
        a3.z = 0f;
        b3.z = 0f;

        Vector2 a = a3;
        Vector2 b = b3;

        Debug.DrawLine(a, b, Color.green, 2f);

        Vector2 deltaScreen = swipe.endPos - swipe.startPos;
        Vector2 dir = deltaScreen.sqrMagnitude > 0.0001f ? deltaScreen.normalized : Vector2.right;
        float speed = deltaScreen.magnitude;

        var hits = Physics2D.LinecastAll(a, b, slashMask);

        HashSet<GameObject> uniqueRoots = new HashSet<GameObject>();
        int hitCount = 0;

        foreach (var h in hits)
        {
            if (h.collider == null) continue;

            // (A) New system: ISlashable + SlashContext
            var slashable = h.collider.GetComponentInParent<ISlashable>();
            if (slashable != null)
            {
                var root = (slashable as MonoBehaviour).gameObject;
                if (!uniqueRoots.Add(root)) continue;

                hitCount++;
                var ctx = new SlashContext(a, b, dir, speed);
                slashable.OnSlashed(ctx);
                continue;
            }

            // (B) Legacy system: EnemyBase + SwipeData
            var enemy = h.collider.GetComponentInParent<EnemyBase>();
            if (enemy != null)
            {
                var root = enemy.gameObject;
                if (!uniqueRoots.Add(root)) continue;

                hitCount++;

                SwipeData data = swipe;
                data.direction = dir; // هم‌جهت با CombatManager

                enemy.OnSlashed(data);
                continue;
            }
        }

        ComboManager.I?.ReportSwipeHits(hitCount);
    }
}
