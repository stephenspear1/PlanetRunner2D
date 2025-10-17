using UnityEngine;

public class AlienPatrol : MonoBehaviour
{
    public float speed = 2f;            // How fast the alien moves
    public float moveDistance = 4f;     // How far the alien moves left/right
    public int damage = 1;              // How much damage the player takes
    public Vector2 respawnOffset = new Vector2(-2f, 1f); // Where the player respawns

    private Rigidbody2D rb;
    private bool movingRight = true;
    private float leftLimit;
    private float rightLimit;
    private Vector2 startPosition;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        startPosition = transform.position;
        leftLimit = startPosition.x;
        rightLimit = startPosition.x + moveDistance;
    }

    void FixedUpdate()
    {
        // Move alien back and forth
        if (movingRight)
        {
            rb.linearVelocity = new Vector2(speed, rb.linearVelocity.y);
            if (transform.position.x >= rightLimit)
                movingRight = false;
        }
        else
        {
            rb.linearVelocity = new Vector2(-speed, rb.linearVelocity.y);
            if (transform.position.x <= leftLimit)
                movingRight = true;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {

            AudioManager.Instance.PlayDamage();
            // Damage player
            PlayerHealth playerHealth = collision.gameObject.GetComponent<PlayerHealth>();
            if (playerHealth != null)
                playerHealth.TakeDamage(damage);

            // Teleport player to safe area
            Vector2 safeSpot = new Vector2(transform.position.x + respawnOffset.x, transform.position.y + respawnOffset.y);
            collision.gameObject.transform.position = safeSpot;

            // Stop player's movement
            Rigidbody2D playerRb = collision.gameObject.GetComponent<Rigidbody2D>();
            if (playerRb != null)
                playerRb.linearVelocity = Vector2.zero;
        }
    }
}
