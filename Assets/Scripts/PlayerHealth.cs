using UnityEngine;
using UnityEngine.SceneManagement; // for reloading the scene

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 3;       // total hearts/lives
    private int currentHealth;      // current health
    private HealthBar healthBar;

    void Start()
    {
        currentHealth = maxHealth;
        healthBar = FindAnyObjectByType<HealthBar>();
        if (healthBar != null)
            healthBar.SetHealth(currentHealth);
    }

    public void TakeDamage(int amount)
    {
        currentHealth -= amount;
        currentHealth = Mathf.Max(0, currentHealth);
        if (healthBar != null)
            healthBar.SetHealth(currentHealth);
        // If player dies, restart level (or go to Game Over screen later)
        if (currentHealth <= 0)
        {
            UIManager.Instance.ShowGameOver();
        }
    }

}

