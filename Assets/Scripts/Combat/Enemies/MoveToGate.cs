using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class MoveToGate : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 2.0f;
    [SerializeField] private bool debugLogs = false;

    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
    }

    private void FixedUpdate()
    {
        if (GameManager.I != null && GameManager.I.IsGameOver) return;

        if (Gate.I == null)
        {
            if (debugLogs) Debug.LogWarning("MoveToGate: Gate.I is NULL (Gate script missing?)");
            return;
        }

        Vector2 target = Gate.I.transform.position;
        Vector2 pos = rb.position;

        Vector2 dir = (target - pos);
        if (dir.sqrMagnitude < 0.0001f) return;

        dir.Normalize();
        rb.MovePosition(pos + dir * moveSpeed * Time.fixedDeltaTime);
    }
}
