using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public Rigidbody2D rb2D;
    public float moveSpeed = 5.0f;
    float horizontalMovement;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // initialise rigidbody component
        rb2D = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 newVelocity = new Vector2(horizontalMovement * moveSpeed, rb2D.linearVelocity.y);
        rb2D.linearVelocity = newVelocity;
    }

    public void Move(InputAction.CallbackContext context)
    {
        // movement on x axis
        horizontalMovement = context.ReadValue<Vector2>().x;
    }
}
