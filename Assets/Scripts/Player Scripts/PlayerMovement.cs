using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour {

    public float speed = 5f;
    private float jumpPower = 12f;

    private Rigidbody2D myBody;
    private Animator anim;

    public Transform groundCheckPosition;
    public LayerMask groundLayer;

    private bool isGrounded;
    
    private float coyoteTime = 0.15f;
    private float coyoteTimeCounter;

    private float hInput;

    void Awake() {
        myBody = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator> ();
    }

    void Update () {
        CheckIfGrounded();
        PlayerJump();
        
        hInput = Input.GetAxisRaw("Horizontal"); 
        
        Debug.Log("My computer thinks the input is: " + hInput); 
    }

    void FixedUpdate() {
        PlayerWalk ();
    }

    void PlayerWalk() {
        if (hInput > 0) {
            myBody.linearVelocity = new Vector2 (speed, myBody.linearVelocity.y);
            ChangeDirection (1);
        } else if (hInput < 0) {
            myBody.linearVelocity = new Vector2 (-speed, myBody.linearVelocity.y);
            ChangeDirection (-1);
        } else {
            myBody.linearVelocity = new Vector2 (0f, myBody.linearVelocity.y);
        }

        anim.SetInteger ("Speed", Mathf.Abs((int)myBody.linearVelocity.x));
    }

    void ChangeDirection(int direction) {
        Vector3 tempScale = transform.localScale;
        tempScale.x = direction;
        transform.localScale = tempScale;
    }

    void CheckIfGrounded() {
        isGrounded = Physics2D.Raycast (groundCheckPosition.position, Vector2.down, 0.1f, groundLayer);

        if (isGrounded) {
            coyoteTimeCounter = coyoteTime; 
            anim.SetBool ("Jump", false);
        } else {
            coyoteTimeCounter -= Time.deltaTime; 
        }
    }

    void PlayerJump() {
        if (Input.GetKeyDown(KeyCode.Space) && coyoteTimeCounter > 0f) {
            myBody.linearVelocity = new Vector2 (myBody.linearVelocity.x, jumpPower);
            anim.SetBool ("Jump", true);
            
            coyoteTimeCounter = 0f; 
        }

        if (Input.GetKeyUp(KeyCode.Space) && myBody.linearVelocity.y > 0f) {
            myBody.linearVelocity = new Vector2 (myBody.linearVelocity.x, myBody.linearVelocity.y * 0.5f);
            coyoteTimeCounter = 0f;
        }
    }

}