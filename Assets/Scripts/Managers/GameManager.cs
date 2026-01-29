using UnityEngine;
using System;

public class GameManager : MonoBehaviour
{
    public static GameManager I { get; private set; }

    [Header("Player")]
    [SerializeField] private int maxHP = 3;

    public int MaxHP => maxHP;
    public int HP { get; private set; }
    public int Score { get; private set; }
    public bool IsGameOver { get; private set; }

    public event Action<int> OnHPChanged;
    public event Action<int> OnScoreChanged;
    public event Action OnGameOver;

    private void Awake()
    {
        if (I != null && I != this)
        {
            Destroy(gameObject);
            return;
        }

        I = this;
        // اگر خواستی بین صحنه‌ها باقی بمونه:
        // DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        StartGame();
    }

    public void StartGame()
    {
        IsGameOver = false;
        HP = Mathf.Clamp(maxHP, 1, 999); // حداقل 1
        Score = 0;

        OnHPChanged?.Invoke(HP);
        OnScoreChanged?.Invoke(Score);
    }

    public void AddScore(int amount)
    {
        if (IsGameOver) return;

        Score += Mathf.Max(0, amount);
        OnScoreChanged?.Invoke(Score);
    }

    public void TakeDamage(int amount)
    {
        if (IsGameOver) return;

        int dmg = Mathf.Max(0, amount);
        HP = Mathf.Clamp(HP - dmg, 0, MaxHP);

        // ✅ برای تست سریع (اگر خواستی بعداً حذف کن)
        Debug.Log($"TakeDamage({dmg}) -> HP={HP}");

        OnHPChanged?.Invoke(HP);

        if (HP == 0)
        {
            IsGameOver = true;
            OnGameOver?.Invoke();
            Debug.Log("GAME OVER");
        }
    }

    public void Heal(int amount)
    {
        if (IsGameOver) return;

        int heal = Mathf.Max(0, amount);
        HP = Mathf.Clamp(HP + heal, 0, MaxHP);

        OnHPChanged?.Invoke(HP);
    }
}
