using UnityEngine;
using System.Collections.Generic;

public class Gate : MonoBehaviour
{
    public static Gate I { get; private set; }

    [Header("Enemy Damage")]
    [SerializeField] private int damagePerHit = 1;

    [Tooltip("Minimum time between HP reductions (prevents HP dropping to 0 instantly).")]
    [SerializeField] private float damageCooldown = 0.25f;

    private float nextDamageTime;

    // Prevent processing same object multiple times
    private readonly HashSet<int> processed = new HashSet<int>();

    private void Awake()
    {
        if (I != null && I != this) { Destroy(gameObject); return; }
        I = this;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (GameManager.I != null && GameManager.I.IsGameOver) return;

        // ✅ Friendly reaches gate: just remove it (no damage)
        if (other.CompareTag("Friendly"))
        {
            DestroyByCollider(other);
            return;
        }

        // ✅ Only enemies damage the gate
        if (!other.CompareTag("Enemy"))
            return;

        // Avoid double-processing (multiple colliders / repeated triggers)
        int id = other.transform.root.GetInstanceID();
        if (!processed.Add(id))
            return;

        // Destroy enemy that reached the gate
        DestroyByCollider(other);

        // Apply damage with cooldown (so HP decreases step-by-step)
        if (Time.time >= nextDamageTime)
        {
            nextDamageTime = Time.time + damageCooldown;
            GameManager.I?.TakeDamage(damagePerHit);
        }
    }

    private void DestroyByCollider(Collider2D col)
    {
        // Best: destroy the object that owns Rigidbody2D (whole enemy/spirit)
        if (col.attachedRigidbody != null)
        {
            Destroy(col.attachedRigidbody.gameObject);
            return;
        }

        // Fallback: destroy collider object
        Destroy(col.gameObject);
    }
}
