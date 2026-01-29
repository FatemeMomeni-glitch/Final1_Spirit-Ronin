using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text hpText;
    [SerializeField] private GameObject gameOverTextObj;

    private void Start()
    {
        if (gameOverTextObj != null)
            gameOverTextObj.SetActive(false);

        // ✅ اینجا حتماً GameManager آماده شده
        var gm = GameManager.I;
        if (gm == null)
        {
            Debug.LogError("UIManager: GameManager not found in scene!");
            return;
        }

        gm.OnScoreChanged += UpdateScore;
        gm.OnHPChanged += UpdateHP;
        gm.OnGameOver += ShowGameOver;

        // ✅ یک بار هم UI را با مقدار فعلی ست کن
        UpdateScore(gm.Score);
        UpdateHP(gm.HP);
    }

    private void OnDestroy()
    {
        var gm = GameManager.I;
        if (gm == null) return;

        gm.OnScoreChanged -= UpdateScore;
        gm.OnHPChanged -= UpdateHP;
        gm.OnGameOver -= ShowGameOver;
    }

    private void UpdateScore(int score)
    {
        if (scoreText != null)
            scoreText.text = $"Score: {score}";
    }

    private void UpdateHP(int hp)
    {
        if (hpText != null)
            hpText.text = $"HP: {hp}";
    }

    private void ShowGameOver()
    {
        if (gameOverTextObj != null)
            gameOverTextObj.SetActive(true);
    }
}
