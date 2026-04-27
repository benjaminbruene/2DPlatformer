using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

//Simple 2D Platformer movement script
//Left/Right with A/D or Arrow Keys
// Jump when grounded (space key)
//Add to the player. Assign GroundCheck and Ground Layer in the Inspector

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovementSimple : MonoBehaviour
{
    //Declare the Rigidbody2D
    private Rigidbody2D rb;

    //Movement Variables
    [Header("Move")]
    public float moveSpeed = 7f;

    //Jump Variables
    [Header("Jump")]
    public float jumpForce = 12f;

    //Ground Check Variables
    [Header("Ground Check")]
    public Transform groundCheck; //Tiny, empty shape at the feet
    public float groundCheckRadius = 0.2f; //Set to "Ground" layer in the Inspector
    public LayerMask groundLayer;


    public float fallYLimit = -10f; 
    private bool isGrounded;
    private bool isDead = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (isDead) return; // stop control after death

        //Horizontal Movement
        float inputX = Input.GetAxisRaw("Horizontal");
        rb.velocity = new Vector2(inputX * moveSpeed, rb.velocity.y);

        //Ground check
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        //Jumping
        if (isGrounded && Input.GetButtonDown("Jump"))
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
        }

        //Fall Dealth
        if (transform.position.y < fallYLimit)
        {
            isDead = true;
            GameManagerSimple.Instance.Lose();
        }
    }

    //Draw a small Ground Check Circle in the Scene View
    private void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }
}
