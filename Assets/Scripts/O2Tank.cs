using UnityEngine;

public class O2Tank : MonoBehaviour
{
    public int scoreValue = 100;         // points for collecting

    private void OnTriggerEnter2D(Collider2D other)
    {


        // Only the player can collect
        if (!other.CompareTag("Player")) return;

        AudioManager.Instance.PlayPickup();
        ScoreDisplay scoreDisplay = FindFirstObjectByType<ScoreDisplay>();
        if (scoreDisplay != null)
        {
            scoreDisplay.AddScore(scoreValue);   // +100 points per tank
        }

        // Add to score if the player has a ScoreComponent
        ScoreComponent score = other.GetComponent<ScoreComponent>();
        if (score != null)
        {
            score.AddScore(scoreValue);
        }

        // Destroy this collectible
        Destroy(gameObject);
    }
}

