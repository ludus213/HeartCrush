using UnityEngine;

/// <summary>
/// Handles player input and controls the character's movement.
/// This script requires a Rigidbody2D and a Collider2D component on the same GameObject.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    [Tooltip("The speed at which the player moves horizontally.")]
    public float moveSpeed = 5f;

    [Tooltip("The force applied when the player jumps.")]
    public float jumpForce = 10f;

    [Tooltip("The speed of the player's dash.")]
    public float dashSpeed = 15f;

    [Tooltip("The duration of the dash in seconds.")]
    public float dashDuration = 0.2f;

    [Header("Wall Cling Settings")]
    [Tooltip("Whether the player can cling to walls.")]
    public bool canWallCling = true;

    [Tooltip("The speed at which the player slides down a wall.")]
    public float wallSlideSpeed = 2f;

    [Header("Ground Check")]
    [Tooltip("A transform representing the position to check for ground.")]
    public Transform groundCheck;

    [Tooltip("The radius of the ground check circle.")]
    public float groundCheckRadius = 0.2f;

    [Tooltip("A layer mask to determine what is considered ground.")]
    public LayerMask groundLayer;

    // --- Private State Variables ---
    private Rigidbody2D rb;
    private float horizontalInput;
    private bool isGrounded;
    private bool isDashing = false;
    public bool IsDashing => isDashing;
    private float dashTimeLeft;
    private bool isWallSliding = false;
    private bool isFacingRight = true; // Robust direction tracking

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // --- Input Handling ---
        horizontalInput = Input.GetAxis("Horizontal");

        // Allow jumping from ground or while sliding on a wall
        if (Input.GetButtonDown("Jump") && (isGrounded || isWallSliding))
        {
            Jump();
        }

        if (Input.GetKeyDown(KeyCode.LeftShift) && !isDashing)
        {
            StartDash();
        }

        // --- State Checks ---
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        if (canWallCling)
        {
            HandleWallCling();
        }

        // --- Dash Timer ---
        HandleDash();
    }

    void FixedUpdate()
    {
        // --- Movement ---
        if (!isDashing && !isWallSliding)
        {
            rb.velocity = new Vector2(horizontalInput * moveSpeed, rb.velocity.y);
            Flip();
        }
    }

    /// <summary>
    /// Flips the character's sprite based on movement direction.
    /// </summary>
    private void Flip()
    {
        if ((isFacingRight && horizontalInput < 0f) || (!isFacingRight && horizontalInput > 0f))
        {
            isFacingRight = !isFacingRight;
            Vector3 localScale = transform.localScale;
            localScale.x *= -1f;
            transform.localScale = localScale;
        }
    }

    /// <summary>
    /// Makes the player jump. Handles both ground and wall jumps.
    /// </summary>
    public void Jump()
    {
        if (isWallSliding)
        {
            // The direction of the wall jump is opposite to the direction the player is facing.
            float wallJumpDirection = isFacingRight ? -1f : 1f;
            Vector2 wallJumpForce = new Vector2(wallJumpDirection * jumpForce, jumpForce);
            rb.velocity = Vector2.zero; // Reset velocity before applying new force
            rb.AddForce(wallJumpForce, ForceMode2D.Impulse);
            isWallSliding = false;
        }
        else if (isGrounded)
        {
            // Standard ground jump
            rb.velocity = new Vector2(rb.velocity.x, 0);
            rb.AddForce(new Vector2(0f, jumpForce), ForceMode2D.Impulse);
        }
    }

    /// <summary>
    /// Initiates the player's dash.
    /// </summary>
    public void StartDash()
    {
        isDashing = true;
        dashTimeLeft = dashDuration;
        float dashDirection = isFacingRight ? 1f : -1f;
        rb.velocity = new Vector2(dashDirection * dashSpeed, 0);
    }

    /// <summary>
    /// Manages the dash timer and concludes the dash.
    /// </summary>
    private void HandleDash()
    {
        if (isDashing)
        {
            if (dashTimeLeft > 0)
            {
                dashTimeLeft -= Time.deltaTime;
            }
            else
            {
                isDashing = false;
                rb.velocity = new Vector2(0, rb.velocity.y);
            }
        }
    }

    /// <summary>
    /// Handles the logic for wall clinging and sliding.
    /// </summary>
    private void HandleWallCling()
    {
        // Use the facing direction to cast the ray
        float direction = isFacingRight ? 1f : -1f;
        RaycastHit2D wallHit = Physics2D.Raycast(transform.position, Vector2.right * direction, 0.4f, groundLayer);

        if (wallHit.collider != null && !isGrounded && horizontalInput != 0)
        {
            isWallSliding = true;
            rb.velocity = new Vector2(rb.velocity.x, Mathf.Clamp(rb.velocity.y, -wallSlideSpeed, float.MaxValue));
        }
        else
        {
            isWallSliding = false;
        }
    }

    // --- Gizmos for Editor Visualization ---
    void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }

        // Gizmo for wall check, now based on facing direction
        float direction = isFacingRight ? 1f : -1f;
        Gizmos.color = Color.blue;
        Gizmos.DrawLine(transform.position, transform.position + new Vector3(direction * 0.4f, 0, 0));
    }
}
