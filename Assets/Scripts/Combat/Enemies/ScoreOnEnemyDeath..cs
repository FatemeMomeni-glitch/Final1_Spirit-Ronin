using UnityEngine;

public class ScoreOnEnemyDeath : MonoBehaviour, IDeathListener
{
    [SerializeField] private int scoreAmount = 2;

    public void OnDeath()
    {
        if (GameManager.I == null) return;
        if (GameManager.I.IsGameOver) return;

        GameManager.I.AddScore(scoreAmount);
    }
}
