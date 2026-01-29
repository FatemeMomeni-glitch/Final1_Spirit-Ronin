using UnityEngine;
using System;
using System.Collections.Generic;

public class DangerZone : MonoBehaviour
{
    public static DangerZone I { get; private set; }

    public event Action<int> OnCountChanged; // تعداد دشمن‌های داخل

    private readonly HashSet<GameObject> enemiesInside = new HashSet<GameObject>();

    [Header("Visual")]
    [SerializeField] private SpriteRenderer ringRenderer;
    [SerializeField] private Color safeColor = new Color(1f, 1f, 1f, 0.25f);
    [SerializeField] private Color dangerColor = new Color(1f, 0f, 0f, 0.45f);

    public int Count => enemiesInside.Count;

    private void Awake()
    {
        if (I != null && I != this) { Destroy(gameObject); return; }
        I = this;

        if (ringRenderer == null)
            ringRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        UpdateVisual();
        OnCountChanged?.Invoke(Count);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Enemy")) return;

        var root = other.attachedRigidbody ? other.attachedRigidbody.gameObject : other.transform.root.gameObject;

        int before = enemiesInside.Count;
        enemiesInside.Add(root);

        if (enemiesInside.Count != before)
        {
            UpdateVisual();
            OnCountChanged?.Invoke(Count);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Enemy")) return;

        var root = other.attachedRigidbody ? other.attachedRigidbody.gameObject : other.transform.root.gameObject;

        int before = enemiesInside.Count;
        enemiesInside.Remove(root);

        if (enemiesInside.Count != before)
        {
            UpdateVisual();
            OnCountChanged?.Invoke(Count);
        }
    }

    public List<GameObject> GetEnemiesInside()
    {
        enemiesInside.RemoveWhere(e => e == null);
        return new List<GameObject>(enemiesInside);
    }

    private void UpdateVisual()
    {
        if (ringRenderer == null) return;
        ringRenderer.color = (Count > 0) ? dangerColor : safeColor;
    }
}
