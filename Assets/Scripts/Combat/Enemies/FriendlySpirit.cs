using UnityEngine;

public class FriendlySpirit : MonoBehaviour, ISlashable
{
    public int healOnSave = 1;
    public int damageOnSlash = 1;

    [SerializeField] private LayerMask friendlyMask;

    private bool saved;

    private void OnEnable()  => InputManager.OnTap += HandleTap;
    private void OnDisable() => InputManager.OnTap -= HandleTap;

    private void HandleTap(Vector2 screenPos)
    {
        if (saved) return;
        if (GameManager.I != null && GameManager.I.IsGameOver) return;

        var cam = Camera.main;
        if (cam == null) return;

        Vector3 w3 = cam.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, 0f));
        Vector2 w = new Vector2(w3.x, w3.y);

        Collider2D hit = Physics2D.OverlapPoint(w, friendlyMask);
        if (hit != null && hit.gameObject == gameObject)
            Save();
    }

    public void OnSlashed(SlashContext ctx)
    {
        if (saved) return;
        if (GameManager.I != null && GameManager.I.IsGameOver) return;

        GameManager.I?.TakeDamage(damageOnSlash);
    }

    private void Save()
    {
        if (saved) return;
        if (GameManager.I != null && GameManager.I.IsGameOver) return;

        saved = true;

        GameManager.I?.Heal(healOnSave);

        // ✅ امتیازدهی یکدست: از ScoreOnDestroy → ScoreManager
        GetComponent<ScoreOnDestroy>()?.AwardScore();

        Destroy(gameObject);
    }
}
