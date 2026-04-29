using UnityEngine;

public class PumpkinMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 8f;

    [Header("Ground Check")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private LayerMask groundLayer;

    [Header("Visual Rotation")]
    [SerializeField] private Transform pumpkinSprite;
    [SerializeField] private float rotationSpeed = 360f;

    private Rigidbody2D rb;
    private float moveInput;
    private bool isGrounded;
    private bool jumpPressed;
    private float lastMoveDirection = 1f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        moveInput = Input.GetAxisRaw("Horizontal");

        isGrounded = Physics2D.OverlapCircle(
            groundCheck.position,
            groundCheckRadius,
            groundLayer
        );

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            jumpPressed = true;
        }

        if (moveInput > 0.01f)
        {
            lastMoveDirection = -1f;
        }
        else if (moveInput < -0.01f)
        {
            lastMoveDirection = 1f;
        }

        RotateSprite();
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);

        if (jumpPressed)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            jumpPressed = false;
        }
    }

    private void RotateSprite()
    {
        if (pumpkinSprite == null) return;

        // Крутится при движении по земле и в воздухе
        if (Mathf.Abs(moveInput) > 0.01f)
        {
            pumpkinSprite.Rotate(0f, 0f, rotationSpeed * lastMoveDirection * Time.deltaTime);
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }
}