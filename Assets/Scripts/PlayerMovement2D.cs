using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement2D : MonoBehaviour
{
    public float moveSpeed = 5f;
    private Rigidbody2D rb;
    private Animator player_anim_controller;

    private Vector2 movement;
    private Vector2 lastMoveDir = Vector2.down;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        player_anim_controller = GetComponent<Animator>();
    }

    void Update()
    {
        float x = 0f, y = 0f;
        if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) y += 1f;
            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) y -= 1f;
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) x -= 1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) x += 1f;
        }
        movement = new Vector2(x, y);
        if (movement.magnitude > 1) movement.Normalize();

        // Animation logic
        bool isRunning = movement.sqrMagnitude > 0.01f;
        if (player_anim_controller != null)
        {
            player_anim_controller.SetBool("isRunning", isRunning);

            int direction = 0; // 0 = Down, 1 = Side, 2 = Up

            // Determine direction based on last nonzero movement
            if (isRunning)
            {
                if (Mathf.Abs(movement.x) > Mathf.Abs(movement.y))
                {
                    direction = 1; // Side
                    lastMoveDir = new Vector2(Mathf.Sign(movement.x), 0);
                    FlipSprite(movement.x);
                }
                else if (movement.y > 0)
                {
                    direction = 2; // Up
                    lastMoveDir = Vector2.up;
                }
                else if (movement.y < 0)
                {
                    direction = 0; // Down
                    lastMoveDir = Vector2.down;
                }
            }
            else
            {
                // Use lastMoveDir to determine idle facing
                if (Mathf.Abs(lastMoveDir.x) > Mathf.Abs(lastMoveDir.y))
                {
                    direction = 1; // Side
                    FlipSprite(lastMoveDir.x);
                }
                else if (lastMoveDir.y > 0)
                {
                    direction = 2; // Up
                }
                else
                {
                    direction = 0; // Down
                }
            }
            player_anim_controller.SetInteger("Direction", direction);
        }
    }

    void FixedUpdate()
    {
        // Apply velocity to the Rigidbody
        rb.linearVelocity = movement * moveSpeed;
    }

    // Flip the player sprite when moving left/right
    void FlipSprite(float moveX)
    {
        if (moveX > 0)
            transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        else if (moveX < 0)
            transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
    }
}
