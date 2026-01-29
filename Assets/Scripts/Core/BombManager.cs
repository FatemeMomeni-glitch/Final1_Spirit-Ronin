using UnityEngine;

public class BombManager : MonoBehaviour
{
    public static BombManager I { get; private set; }

    [Header("Bomb")]
    [SerializeField] private int bombs = 3;

    public int Bombs => bombs;

    private void Awake()
    {
        if (I != null && I != this) { Destroy(gameObject); return; }
        I = this;

        Debug.Log("BombManager Awake OK");
    }

    public bool CanUseBomb()
    {
        if (bombs <= 0) return false;
        if (GameManager.I != null && GameManager.I.IsGameOver) return false;
        if (DangerZone.I == null) return false;
        return DangerZone.I.Count > 0;
    }

    public void UseBomb()
    {
        Debug.Log($"UseBomb called. bombs={bombs} dz={(DangerZone.I!=null ? DangerZone.I.Count : -1)}");

        if (!CanUseBomb()) return;

        var enemies = DangerZone.I.GetEnemiesInside();
        if (enemies.Count == 0) return;

        bombs--;

        int destroyed = 0;
        foreach (var e in enemies)
        {
            if (e == null) continue;

       
            var rb = e.GetComponent<Rigidbody2D>();
            if (rb != null) Destroy(rb.gameObject);
            else Destroy(e);

            destroyed++;
        }

        Debug.Log($"SMART BOMB -> destroyed={destroyed}, bombsLeft={bombs}");

      
    }
}
