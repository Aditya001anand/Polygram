using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] float speed = 10f;
    [SerializeField] float jumpSpeed = 5f;

    // Component References
    Rigidbody2D myRigidbody;
    Animator myAnimator;
    BoxCollider2D myBoxCollider;

    // Input Variable
    Vector2 moveInput;

    void Start()
    {
        // Get all the components we need when the game starts
        myRigidbody = GetComponent<Rigidbody2D>();
        myAnimator = GetComponent<Animator>();
        myBoxCollider = GetComponent<BoxCollider2D>();
    }

    void Update()
    {
        // Non-physics stuff like flipping the sprite can go here.
        // It responds faster to input than FixedUpdate.
        FlipSprite();
    }

    void FixedUpdate()
    {
        // All physics calculations should be in FixedUpdate for smooth, consistent results.
        Run();
    }

    // --- INPUT SYSTEM METHODS ---

    void OnMove(InputValue value)
    {
        // This method is called by the Player Input component whenever you move.
        moveInput = value.Get<Vector2>();
    }

    void OnJump(InputValue value)
    {
        // Ground Check: Make sure the player is touching the "Ground" layer.
        if (!myBoxCollider.IsTouchingLayers(LayerMask.GetMask("Ground")))
        {
            return; // If not touching the ground, do nothing.
        }

        // Check if the jump button was pressed.
        if (value.isPressed)
        {
            // FIX: We SET the y velocity instead of adding to it.
            // This gives a consistent jump height every time.
            myRigidbody.velocity = new Vector2(myRigidbody.velocity.x, jumpSpeed);
        }
    }

    // --- ACTION METHODS ---

    void Run()
    {
        // Create the player's new velocity based on input, but keep the current vertical speed.
        Vector2 playerVelocity = new Vector2(moveInput.x * speed, myRigidbody.velocity.y);
        myRigidbody.velocity = playerVelocity;

        // Check if the player is moving horizontally.
        bool playerHasHorizontalSpeed = Mathf.Abs(myRigidbody.velocity.x) > Mathf.Epsilon;

        // FIX: Simplified the animator logic to a single line.
        myAnimator.SetBool("isRunning", playerHasHorizontalSpeed);
    }

void FlipSprite()
{
    // Flip based on actual move input, not velocity
    bool playerHasHorizontalInput = Mathf.Abs(moveInput.x) > Mathf.Epsilon;

    if (playerHasHorizontalInput)
    {
        transform.localScale = new Vector2(Mathf.Sign(moveInput.x), 1f);
    }
}

}