using System;
using UnityEngine;
using FMODUnity;
using FMOD.Studio;

public class RatController : MonoBehaviour
{
    public float speed;
    public float jumpHeight;
    public bool isGrounded; //todo turn private
    public Vector3 groundCheckPosition; //position to check for ground
    public float groundCheckRadius; //radius of where to check for ground
    public LayerMask groundLayers; //what layers make up the gounrd objects
    [SerializeField] private EventReference ratstepEvent;
    [SerializeField] private EventReference ratJumpEvent;
    bool playingSound;
    private static RatController rcSingleton;
    private EventInstance start;

    public Transform respawnPoint;

    private Animator animator;


    public bool facingRight; //if the player is facing right then true
    private Rigidbody2D rb;

    public GameObject joystick;




    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        if (rcSingleton)
        {
            Destroy(this);
        }
        else
        {
            rcSingleton = this;
        }
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        ratstepEvent = RuntimeManager.PathToEventReference("event:/ratStep");
        ratJumpEvent = RuntimeManager.PathToEventReference("event:/ratJump");
        start = RuntimeManager.CreateInstance(ratstepEvent);
        playingSound = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (SingleMicrogameManager.isGameplayActive)
        {
            MovePlayer();
            animator.SetBool("jumping", !isGrounded);
        }

    }

    private void FixedUpdate()
    {
        // performing ground check

        //reset grounded
        isGrounded = false;

        // check for collision
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position + groundCheckPosition, groundCheckRadius, groundLayers);

        //if at least 1 collider returned
        if (colliders.Length >= 1)
        {

            isGrounded = true;
        }
    }

    private void OnDrawGizmos()
    {

        if (isGrounded)
        {
            Gizmos.color = Color.cyan;
        }
        else
        {
            Gizmos.color = Color.magenta;
        }
        // draw a circle for the ground check
        Gizmos.DrawWireSphere(transform.position + groundCheckPosition, groundCheckRadius);

    }

    private void MovePlayer()
    {
        //process our horizontal movement
        // look at input
        float xValue = joystick.GetComponent<JoystickTest>().GetAxis("Horizontal"); // -1, 0 , 1;
        animator.SetFloat("speed", Math.Abs(rb.linearVelocityX));



        if ((xValue > 0) && !facingRight)
        {
            GetComponent<SpriteRenderer>().flipX = false;
            facingRight = true;
            if (!playingSound)
            {
                start.start();
                playingSound = true;
            }
        }
        else if ((xValue < 0) && facingRight)
        {
            GetComponent<SpriteRenderer>().flipX = true;
            facingRight = false;
            if (!playingSound)
            {
                start.start();
                playingSound = true;
            }
        }

        // update the x velocity only;
        rb.linearVelocityX = xValue * speed;
        if (rb.linearVelocityX == 0 && playingSound)
        {
            Debug.Log("in here");
            start.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
            playingSound = false;
        }




    }

    public void PlayerJump()
    {
        Debug.Log("e");
        if (isGrounded)
        {
            RuntimeManager.PlayOneShot(ratJumpEvent, transform.position); //jump noise
            // make the player jump
            rb.linearVelocityY = jumpHeight;
        }
    }

    public void OnDestroy()
    {
        start.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
        start.release();
    }






}

