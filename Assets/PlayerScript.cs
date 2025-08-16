using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    [SerializeField] private float jumpForce = 5f;
    [SerializeField] private float crouchScale = 0.5f; // Scale factor when crouching
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Collider2D playerCollider;
    private Animator animator;
    private Vector3 originalScale;
    private Vector2 originalColliderSize;
    private bool isGrounded = true;
    private bool isAlive = true;
    private int jumpCount = 0;
    private bool isCrouching = false;
    public LogicScript logic;

    void Start()
    {
        originalScale = transform.localScale; // Store the original scale
        originalColliderSize = playerCollider.bounds.size; // Store the original collider size
        animator = GetComponent<Animator>();

        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();//Get component at runtime
    }

    void Update()
    {
        if (isAlive)
        {
            CheckGroundStatus();
            logic.addtoScore();

            // Jumping
            if ((Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow)) && (isGrounded || jumpCount < 2))
            {
                rb.velocity = Vector2.up * jumpForce;
                jumpCount++;
                animator.SetBool("isjumping", true);
            }

            // Crouching
            if ((Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S)) && isGrounded)
            {
                Crouch();
            }
            else if (Input.GetKeyUp(KeyCode.DownArrow) || Input.GetKeyUp(KeyCode.S))
            {
                StandUp();
            }
        }
        else 
        {
            logic.gameover();
        }
    }

    private void CheckGroundStatus()
    {
        if (transform.position.y <= -2.95f)
        {
            isGrounded = true;
            jumpCount = 0; // Reset jump count when player is grounded
            animator.SetBool("isjumping", false);
        }
        else
        {
            isGrounded = false;
        }
    }

    private void Crouch()
    {
        if (!isCrouching)
        {
            transform.localScale = new Vector3(originalScale.x, originalScale.y * crouchScale, originalScale.z);
            playerCollider.offset = new Vector2(playerCollider.offset.x, playerCollider.offset.y * crouchScale);
            isCrouching = true;
        }
    }

    private void StandUp()
    {
        if (isCrouching)
        {
            transform.localScale = originalScale;
            playerCollider.offset = new Vector2(playerCollider.offset.x, playerCollider.offset.y / crouchScale);
            isCrouching = false;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.transform.CompareTag("Obstacle"))
        {
            isAlive = false;
            logic.gameover();
            Destroy(gameObject);
        }

        // Reset jump count when hitting the ground
        if (collision.transform.CompareTag("Ground"))
        {
            isGrounded = true;
            jumpCount = 0;
            animator.SetBool("isjumping", false);
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.transform.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }
}
