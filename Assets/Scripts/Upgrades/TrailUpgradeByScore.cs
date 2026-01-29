using UnityEngine;

public class TrailUpgradeByScore : MonoBehaviour
{
    [SerializeField] private TrailRenderer trail;

    [Header("Trail Times")]
    [SerializeField] private float baseTime = 0.25f;
    [SerializeField] private float timeAt10 = 0.35f;
    [SerializeField] private float timeAt20 = 0.50f;
    [SerializeField] private float timeAt30 = 0.70f;

    private void Awake()
    {
        if (trail == null) trail = GetComponent<TrailRenderer>();
    }

    private void OnEnable()
    {
        if (GameManager.I != null)
            GameManager.I.OnScoreChanged += OnScoreChanged;
    }

    private void OnDisable()
    {
        if (GameManager.I != null)
            GameManager.I.OnScoreChanged -= OnScoreChanged;
    }

    private void Start()
    {
        ApplyTime(GameManager.I != null ? GameManager.I.Score : 0);
    }

    private void OnScoreChanged(int score)
    {
        ApplyTime(score);
    }

    private void ApplyTime(int score)
    {
        if (trail == null) return;

        float t = baseTime;

        if (score >= 30) t = timeAt30;
        else if (score >= 20) t = timeAt20;
        else if (score >= 10) t = timeAt10;

        trail.time = t;
        // Debug.Log("Trail time set to: " + t);
    }
}
