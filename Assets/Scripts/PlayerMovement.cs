using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{

    public Rigidbody2D rb;

    [Header("GravityShits")]
    public float baseGravity = 2f;
    public float maxFallSpeed = 20f;
    public float fallSpeedMultiplier = 2f;


    [Header("Moving")]
    public float moveSpeed = 5f;
    float horizontalMove;


    [Header("Jumping")]
    public float jumpForce = 5f;
    public int maxJumps = 1;
    int jumpsRemaining;

    [Header("GroundCheck")]
    public Transform groundCheckPos;
    public Vector2 groundCheckSize = new Vector2(.5f, .05f);
    public LayerMask groundLayer;

    [Header("WallCheck")]
    public Transform wallCheckPos;
    public Vector2 wallCheckSize = new Vector2(.5f, .05f);
    public LayerMask wallLayer;


    // void Awake()
    // {
    //     jumpsRemaining = Mathf.Max(0, maxJumps);
    // }

    // Update is called once per frame
    void Update()
    {
        rb.linearVelocityX = horizontalMove * moveSpeed;
        CheckingGround();
        Gravity();
    }

    private void Gravity()
    {
        if (rb.linearVelocityY < 0)
        {
            rb.gravityScale = baseGravity * fallSpeedMultiplier;
            rb.linearVelocityY = Mathf.Max(rb.linearVelocityY, -maxFallSpeed);
        }
        else
        {
            rb.gravityScale = baseGravity;
        }
    }

    public void Jump(InputAction.CallbackContext ct)
    {
        if (jumpsRemaining > 0)
        {
            // Full jump, hold jump button
            if (ct.performed)
            {
                rb.linearVelocityY = jumpForce;
                jumpsRemaining--;
            }

            // Short jump, tap jump button
            else if (ct.canceled)
            {
                rb.linearVelocityY *= 0.5f;
                jumpsRemaining--;

            }
        }
    }
    public void Move(InputAction.CallbackContext ct)
    {
        horizontalMove = ct.ReadValue<Vector2>().x;
    }

    private void OnDrawGizmosSelected()
    {
        // Ground Check Gizmo
        Gizmos.color = Color.white;
        Gizmos.DrawWireCube(groundCheckPos.position, groundCheckSize);

        // Wall Check Gizmo
        Gizmos.color = Color.blue;
        Gizmos.DrawWireCube(wallCheckPos.position, wallCheckSize);

    }

    private void CheckingGround()
    {
        if (Physics2D.OverlapBox(groundCheckPos.position, groundCheckSize, 0, groundLayer))
        {
            jumpsRemaining = maxJumps;
        }
    }

    // void OnCollisionEnter2D(Collision2D collision)
    // {
    //     for (int i = 0; i < collision.contactCount; i++)
    //     {
    //         if (collision.GetContact(i).normal.y > 0.5f)
    //         {
    //             jumpsRemaining = Mathf.Max(0, maxJumps);
    //             return;
    //         }
    //     }
    // }
}
