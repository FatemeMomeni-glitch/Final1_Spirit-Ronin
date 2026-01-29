using UnityEngine;

public abstract class EnemyBase : MonoBehaviour
{
    [Header("Base")]
    public bool dead = false;

    public virtual void OnSlashed(SwipeData data) { }
    public virtual void OnTapped(Vector2 screenPos) { }

    protected virtual void Die()
    {
        dead = true;
        Destroy(gameObject);
    }
}
