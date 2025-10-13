using UnityEngine;
using UnityEngine.SceneManagement; // for reloading the scene

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 3;       // total hearts/lives
    private int currentHealth;      // current health

    void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int amount)
    {
        currentHealth -= amount;
        Debug.Log("Player hit! Health: " + currentHealth);

        // If player dies, restart level (or go to Game Over screen later)
        if (currentHealth <= 0)
        {
            Debug.Log("Player died! Restarting level...");
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    // Optional helper for healing if you add health pickups later
    public void Heal(int amount)
    {
        currentHealth += amount;
        if (currentHealth > maxHealth)
            currentHealth = maxHealth;

        Debug.Log("Player healed! Health: " + currentHealth);
    }
}

