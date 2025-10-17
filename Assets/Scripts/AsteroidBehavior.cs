using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class AsteroidBehavior : MonoBehaviour
{
    public float fallSpeed = 6f;         // downward speed (units/sec)
    public int damageOnHit = 1;          // damage to apply to player
    public float lifetime = 12f;         // safety destroy in case it misses ground

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        // optional: ensure it won't rotate on impact
        rb.freezeRotation = true;

        // set an initial downward velocity
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, -Mathf.Abs(fallSpeed));

        // safety destroy
        Destroy(gameObject, lifetime);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // If it hits the player, damage them and destroy the asteroid
        if (collision.collider.CompareTag("Player"))
        {
            AudioManager.Instance.PlayDamage();
            PlayerHealth ph = collision.collider.GetComponent<PlayerHealth>();
            if (ph != null)
            {
                ph.TakeDamage(damageOnHit);
            }

            Destroy(gameObject);
            return;
        }

        // If it hits the ground, destroy the asteroid
        if (!collision.collider.CompareTag("Player"))
        {
            AudioManager.Instance.PlayAsteroid();
            Destroy(gameObject);
            return;
        }

    }
}