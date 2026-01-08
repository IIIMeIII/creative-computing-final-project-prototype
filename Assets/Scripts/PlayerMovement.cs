using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public Rigidbody2D rb2D;
    [Header("Movement")]
    public float moveSpeed = 5.0f;
    float horizontalMovement;

    [Header("Jumping")]
    public float jumpHeight = 5f;
    public int maxJumps = 2;
    int jumpsRemaining;

    [Header("GroundCheck")]
    public Transform groundCheckPos; // used to get coordinates
    public Vector2 groundCheckSize = new Vector2(0.5f, 0.5f);
    public LayerMask groundLayer;   // used to check if the player is touching anything labled as ground

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // get RigidBody2D component and assign it to variable
        rb2D = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        //maintain vertical velocity while changing horizontal 
        Vector2 newVelocity = new Vector2(horizontalMovement * moveSpeed, rb2D.linearVelocity.y);
        rb2D.linearVelocity = newVelocity;

        GroundCheck();
        Debug.Log(jumpsRemaining);

    }

    public void Move(InputAction.CallbackContext context)
    {
        // movement on x axis
        horizontalMovement = context.ReadValue<Vector2>().x;
    }

    private void GroundCheck()
    {
        // if the groundCheck box is overlapping the groundLayer
        if (Physics2D.OverlapBox(groundCheckPos.position, groundCheckSize, 0, groundLayer))
        {
            // reset player jumps
            jumpsRemaining = maxJumps;
        }
    }

    public void Jump(InputAction.CallbackContext context)
    {
        // check if the player is still able to jump
        if (jumpsRemaining > 0)
        {
            // hold: max jump height
            if (context.performed)
            {
                //maintain horizontal velocity while changing vertical 
                Vector2 newVelocity = new Vector2(rb2D.linearVelocity.x, jumpHeight);
                rb2D.linearVelocity = newVelocity;

                jumpsRemaining--;
            }
            // tap: half jump height
            else if (context.canceled)
            {
                Vector2 newVelocity = new Vector2(rb2D.linearVelocity.x, jumpHeight / 2);
                rb2D.linearVelocity = newVelocity;
                
                jumpsRemaining--;
            }
        }
    }

    // visual for groundCheckSize
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(groundCheckPos.position, groundCheckSize);
    }
}
