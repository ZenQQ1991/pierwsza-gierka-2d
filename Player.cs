using System;
using UnityEngine;

public class Player : MonoBehaviour
{


    private Animator anim;
    private Rigidbody2D rb;


    [Header("Movement details")]
    [SerializeField] private float moveSpeed = 3.5f;
    [SerializeField] private float jumpForce = 8;
    private bool facingRight = true;
    private float xInput;
    private bool canMove = true;
    private bool canJump = true;

    [Header("Collision detection")]
    [SerializeField] private float groundCheckDistance ;
    private bool isGrounded;
    [SerializeField] private LayerMask whatisGround;





    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponentInChildren<Animator>();
    }


    private void Update()
    {
        HandleCollision();
        HandleImput();
        HandleMovement();
        HandleAnimations();
        HandleFlip();

    }


    public void EnableMovementAndJump(bool enable)
    {
        canMove = enable;
        canJump = enable;
    }



    private void HandleAnimations()
    {
        anim.SetFloat("xVelocity", rb.linearVelocity.x);
        anim.SetFloat("yVelocity", rb.linearVelocity.y);
        anim.SetBool("isGrounded", isGrounded);

    }





    private void HandleImput()
    {
        xInput = Input.GetAxisRaw("Horizontal");

        if (Input.GetKeyDown(KeyCode.Space))
        {
            TryToJump();
        }

        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            TryToAttack();
        }
    }

    private void TryToAttack()
    {
        if (isGrounded)
        {
            anim.SetTrigger("attack");
        }
    }

    private void TryToJump()
        {
            if(isGrounded && canJump)
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
     


    private void HandleMovement()
        {
            if(canMove == true)
                rb.linearVelocity = new Vector2(xInput * moveSpeed, rb.linearVelocity.y);
            else
                rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
    }



    private void HandleCollision() //to tylko wykrywa kolizjê z pod³og¹
    {
        isGrounded = Physics2D.Raycast(transform.position, Vector2.down, groundCheckDistance, whatisGround);
    } 


    private void HandleFlip()
    {
        if (rb.linearVelocity.x > 0 && facingRight == false)
            Flip();
        else if (rb.linearVelocity.x < 0 && facingRight == true)
            Flip();
    }

    private void Flip()
    {
        transform.Rotate(0, 180, 0);
        facingRight = !facingRight;
    }

    private void OnDrawGizmos() // to tylko pokazuje linie do kolizji z pod³og¹
    {
        Gizmos.DrawLine(transform.position, transform.position + new Vector3(0, -groundCheckDistance));
    }
}
