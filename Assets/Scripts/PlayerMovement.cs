using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Animator))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float jumpForce = 7f;

    [Header("Air Control")]
    [Range(0f, 1f)] public float airControl = 0.25f;
    public float airControlSpeed = 5f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.14f;
    public LayerMask groundLayer;

    // Animation parameter names (change if your Animator uses different names)
    const string ANIM_RUN = "Run";
    const string ANIM_GROUNDED = "grounded";
    const string ANIM_YVEL = "yVel";
    const string ANIM_JUMP = "Jump";

    Rigidbody2D rb;
    Animator anim;

    bool grounded;
    float horizontalInput;
    bool jumpRequested;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        if (anim == null)
            Debug.LogWarning("Animator missing on Player!");
    }

    void Update()
    {
        // Read input
        horizontalInput = Input.GetAxis("Horizontal");

        // Jump request (use GetKeyDown to trigger once)
        if ((Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W)) && grounded)
        {
            jumpRequested = true;
        }

        // Visual sprite flip
        if (horizontalInput > 0.01f) transform.localScale = new Vector3(4f, 4f, 4f);
        else if (horizontalInput < -0.01f) transform.localScale = new Vector3(-4f, 4f, 4f);

        // Update animator (non-physics values)
        if (anim != null)
        {
            // Run should be true only when grounded and moving
            anim.SetBool(ANIM_RUN, grounded && Mathf.Abs(horizontalInput) > 0.01f);
            anim.SetBool(ANIM_GROUNDED, grounded);
            // yVel will be set in FixedUpdate based on rb.linearVelocity.y for consistency,
            // but setting a fallback here ensures no NaN on first frame
        }
    }

    void FixedUpdate()
    {
        // Ground check
        grounded = (groundCheck != null) && Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        // Compute desired X velocity
        float desiredX = horizontalInput * moveSpeed;
        float currentX = rb.linearVelocity.x;

        if (grounded)
        {
            // Full control on ground
            rb.linearVelocity = new Vector2(desiredX, rb.linearVelocity.y);
        }
        else
        {
            // Limited air control
            float maxDelta = airControl * airControlSpeed * Time.fixedDeltaTime * moveSpeed;
            float newX = Mathf.MoveTowards(currentX, desiredX, maxDelta);
            rb.linearVelocity = new Vector2(newX, rb.linearVelocity.y);
        }

        // Handle jump request (apply once)
        if (jumpRequested)
        {
            AudioManager.Instance.PlayJump();
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            jumpRequested = false;

        }

    }

    // Optional visualizer
    void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}