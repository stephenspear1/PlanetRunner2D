using UnityEngine;
using UnityEngine.SceneManagement;

public class Crater : MonoBehaviour
{

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        // Try to damage the player enough to kill them using existing PlayerHealth
        PlayerHealth ph = other.GetComponent<PlayerHealth>();
        if (ph != null)
        {
            // Use maxHealth so TakeDamage triggers death logic
            ph.TakeDamage(ph.maxHealth);
        }
        else
        {
            // Fallback: reload scene immediately if no PlayerHealth component
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

    }
}
