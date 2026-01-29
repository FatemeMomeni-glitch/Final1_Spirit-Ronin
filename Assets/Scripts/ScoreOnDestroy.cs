using UnityEngine;

public class ScoreOnDestroy : MonoBehaviour
{
    [Header("Score")]
    [Min(0)] public int scoreValue = 2;

    [Header("Safety")]
    public bool onlyOnce = true;

    private bool awarded;

    // این متد رو وقتی دشمن واقعاً نابود شد صدا بزن
    public void AwardScore()
    {
        if (onlyOnce && awarded) return;
        awarded = true;

        if (ScoreManager.I != null)
            ScoreManager.I.AddScore(scoreValue);
        else
            Debug.LogWarning("ScoreOnDestroy: ScoreManager not found in scene!");
    }
}
