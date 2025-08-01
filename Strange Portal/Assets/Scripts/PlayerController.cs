using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 5f; // Speed of the player
    public float jumpForce = 5f; // Jump force of the player
    private Rigidbody rb; // Reference to the player's Rigidbody component

    void Start()
    {
        rb = GetComponent<Rigidbody>(); // Get the Rigidbody component attached to the player
    }

    void Update()
    {
        Move(); // Call the Move function to handle player movement
    }

    void Move()
    {
        float moveHorizontal = Input.GetAxis("Horizontal"); // Get horizontal input (A/D or Left/Right arrow keys)
        float moveVertical = Input.GetAxis("Vertical"); // Get vertical input (W/S or Up/Down arrow keys)

        Vector3 movement = new Vector3(moveHorizontal, 0.0f, moveVertical); // Create a movement vector based on input
        rb.AddForce(movement * speed); // Apply force to the Rigidbody for movement

        if (Input.GetButtonDown("Jump") && Mathf.Abs(rb.velocity.y) < 0.01f) // Check if jump button is pressed and player is grounded
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse); // Apply an upward force for jumping
        }
    }
}
