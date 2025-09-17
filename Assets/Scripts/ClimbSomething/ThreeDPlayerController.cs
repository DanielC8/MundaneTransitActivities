using UnityEngine;
using UnityEngine.SocialPlatforms;

public class ThreeDPlayerController : MonoBehaviour
{
    public float speed;
    public float jumpHeight;
    public bool isGrounded; //todo turn private
    public Vector3 groundCheckPosition; //position to check for ground
    public float groundCheckRadius; //radius of where to check for ground
    public LayerMask groundLayers; //what layers make up the gounrd objects



    public Transform respawnPoint;


    private bool facingRight; //if the player is facing right then true
    private Rigidbody rb;

    public GameObject joystick;

    public ThreeDJoystickTest ThreeDJoystickTest;




    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        facingRight = true;
        ThreeDJoystickTest = joystick.GetComponent<ThreeDJoystickTest>();
        speed = 2;
        print("the speed is" + speed);
        

    }

    // Update is called once per frame
    void Update()
    {
       
        if (SingleMicrogameManager.isGameplayActive || true)
        {
            MovePlayer();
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
        float xValue = joystick.GetComponent<ThreeDJoystickTest>().GetAxis("Horizontal"); // -1, 0 , 1;
        //print("the x value is: " + xValue);




        if ((Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A)) && !facingRight)
        {
            GetComponent<SpriteRenderer>().flipX = true;
            facingRight = true;
        }
        else if ((Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D)) && facingRight)
        {
            GetComponent<SpriteRenderer>().flipX = false;
            facingRight = false;
        }

        // update the x velocity only;
        // if (xValue > 0 && ThreeDJoystickTest.angle < 1.57 && ThreeDJoystickTest.angle > 0.78)//normal directional movements
        // {
        //     transform.position += xValue * speed * new Vector3(ThreeDJoystickTest.angle, 0, 1 + ThreeDJoystickTest.angle * 3) * Time.deltaTime *2;
        //     print("Going right forward");
        // }
        // else if (xValue < 0 && ThreeDJoystickTest.angle < 2.35 && ThreeDJoystickTest.angle > 1.57)//normal directional movements
        // {
        //     transform.position += -xValue * speed * new Vector3(-ThreeDJoystickTest.angle, 0, 1 + ThreeDJoystickTest.angle * 3) * Time.deltaTime / 2 *3;
        //     print("Going left forward");
        // }
        // else if (xValue < 0 && ThreeDJoystickTest.angle > -2.35 && ThreeDJoystickTest.angle < 01.57)
        // {
        //     transform.position += -xValue * speed * new Vector3(ThreeDJoystickTest.angle, 0, -1 + ThreeDJoystickTest.angle * 3) * Time.deltaTime;
        //     print("going back left");
        // }
        // else if (xValue > 0 && ThreeDJoystickTest.angle > -1.57 && ThreeDJoystickTest.angle < -0.78)
        // {
        //     transform.position += xValue * speed * new Vector3(-ThreeDJoystickTest.angle, 0, -1 + ThreeDJoystickTest.angle * 3) * Time.deltaTime/2*3;
        //     print("going back right");
        // }


        // else if (xValue > 0 && ThreeDJoystickTest.angle < 0.78 && ThreeDJoystickTest.angle > 0)
        // {
        //     transform.position += xValue * speed * new Vector3(1 + ThreeDJoystickTest.angle * 3, 0, ThreeDJoystickTest.angle * 3) * Time.deltaTime;
        // }
        // else if (xValue < 0 && ThreeDJoystickTest.angle > 2.36 && ThreeDJoystickTest.angle < 3.14)
        // {
        //     transform.position += -xValue * speed * new Vector3(-1 - ThreeDJoystickTest.angle, 0, ThreeDJoystickTest.angle) * Time.deltaTime/3*2;
        // }
        // else if (xValue < 0 && ThreeDJoystickTest.angle < -2.36 && ThreeDJoystickTest.angle > -3.14)
        // {
        //     transform.position += -xValue * speed * new Vector3(-1 + ThreeDJoystickTest.angle * 3, 0, ThreeDJoystickTest.angle * 3) * Time.deltaTime/3;
        // }
        // else if (xValue > 0 && ThreeDJoystickTest.angle < 0 && ThreeDJoystickTest.angle > -0.78)
        // {
        //     transform.position += xValue * speed * new Vector3(1 - ThreeDJoystickTest.angle * 3, 0, ThreeDJoystickTest.angle * 3) * Time.deltaTime;
        // }
        Vector3 dir2 = new Vector3(ThreeDJoystickTest.normalizedDirection.x, 0, ThreeDJoystickTest.normalizedDirection.y);
        transform.Translate(dir2 * speed * Time.deltaTime);
        
        //



    }

    public void PlayerJump()
    {
        
        if (isGrounded)
        {
            // make the player jump
            //rb.linearVelocityY = jumpHeight;
        }
    }


    



}

