using UnityEngine;
using TMPro;
using System;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager I { get; private set; }

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI scoreText;

    [Header("Format")]
    [SerializeField] private string prefix = "Score: ";

    public int Score { get; private set; }

    // ✅ BossSpawner و بقیه اینو گوش میدن
    public event Action<int> OnScoreChanged;

    private void Awake()
    {
        if (I != null && I != this)
        {
            Destroy(gameObject);
            return;
        }

        I = this;
        UpdateUI();
        OnScoreChanged?.Invoke(Score);
    }

    public void AddScore(int amount)
    {
        if (amount == 0) return;

        Score += amount;
        if (Score < 0) Score = 0;

        UpdateUI();
        OnScoreChanged?.Invoke(Score);
    }

    public void ResetScore()
    {
        Score = 0;
        UpdateUI();
        OnScoreChanged?.Invoke(Score);
    }

    private void UpdateUI()
    {
        if (scoreText != null)
            scoreText.text = prefix + Score.ToString();
    }
}
