using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController2D : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float jumpForce = 12f;
    [SerializeField] private float dodgeSpeed = 13f;
    [SerializeField] private float dodgeDuration = 0.18f;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask groundLayer;

    private Rigidbody2D body;
    private float moveInput;
    private float dodgeTimer;
    private bool jumpQueued;
    private bool dodgeQueued;
    private bool facingRight = true;
    private bool touchInputActive;

    public bool IsGrounded { get; private set; }

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        float keyboard = Input.GetAxisRaw("Horizontal");
        if (!touchInputActive) moveInput = keyboard;

        if (Input.GetButtonDown("Jump")) jumpQueued = true;
        if (Input.GetKeyDown(KeyCode.LeftShift)) dodgeQueued = true;

        if (groundCheck != null)
            IsGrounded = Physics2D.OverlapCircle(groundCheck.position, 0.16f, groundLayer);

        if (moveInput > 0.01f && !facingRight) Flip();
        else if (moveInput < -0.01f && facingRight) Flip();
    }

    private void FixedUpdate()
    {
        if (dodgeTimer > 0f)
        {
            dodgeTimer -= Time.fixedDeltaTime;
            body.velocity = new Vector2((facingRight ? 1f : -1f) * dodgeSpeed, body.velocity.y);
            return;
        }

        body.velocity = new Vector2(moveInput * moveSpeed, body.velocity.y);

        if (jumpQueued && IsGrounded)
            body.velocity = new Vector2(body.velocity.x, jumpForce);

        if (dodgeQueued && dodgeTimer <= 0f)
            dodgeTimer = dodgeDuration;

        jumpQueued = false;
        dodgeQueued = false;
    }

    public void SetMoveInput(float value)
    {
        moveInput = Mathf.Clamp(value, -1f, 1f);
        touchInputActive = Mathf.Abs(moveInput) > 0.01f;
    }
    public void Jump() => jumpQueued = true;
    public void Dodge() => dodgeQueued = true;

    private void Flip()
    {
        facingRight = !facingRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1f;
        transform.localScale = scale;
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(groundCheck.position, 0.16f);
    }
}