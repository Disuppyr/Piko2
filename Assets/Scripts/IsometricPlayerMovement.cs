// Unity C# Script: 2D Isometric Character Movement (Rigidbody2D & Collider2D compatible)
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;

    private Rigidbody2D rb;
    private Vector2 movementInput;

    // Isometric directions: X = right/left, Y = up/down
    private static readonly Vector2 isoRight = new Vector2(1, 0.5f).normalized;
    private static readonly Vector2 isoUp = new Vector2(-1, 0.5f).normalized;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            Debug.LogError("PlayerMovement requires a Rigidbody2D component.");
        }
    }

    void Update()
    {
        // Get input using the new Unity Input System (WASD or Arrow keys)
        float horizontal = 0f;
        float vertical = 0f;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
                horizontal -= 1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
                horizontal += 1f;
            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed)
                vertical += 1f;
            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed)
                vertical -= 1f;
        }

        movementInput = new Vector2(horizontal, vertical).normalized;
    }

    void FixedUpdate()
    {
        // Convert input to isometric direction
        Vector2 isoMove = (isoRight * movementInput.x + isoUp * movementInput.y) * moveSpeed;
        rb.linearVelocity = isoMove;
    }
}