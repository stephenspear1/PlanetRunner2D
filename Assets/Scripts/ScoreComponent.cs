using UnityEngine;
using UnityEngine.UI;

public class ScoreComponent : MonoBehaviour
{
    public int score;
    public Text scoreText;

    public void AddScore(int amount)
    {
        score += amount;
        Debug.Log("Score: " + score);

        if (scoreText != null)
            scoreText.text = "Score: " + score;
    }
}
