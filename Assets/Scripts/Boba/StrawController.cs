using FMODUnity;
using Unity.VisualScripting;
using UnityEngine;
using FMOD.Studio;

public class StrawController : MonoBehaviour
{
    public float speed;
    private Rigidbody2D rb;
    public bool movingRight;
    public bool isMovingSide;
    private bool clicked;

    public GameObject halfLid;
    public GameObject fullCup;
    [SerializeField] private EventReference stabEvent;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        movingRight = true;
        isMovingSide = true;
        clicked = false;
        stabEvent = RuntimeManager.PathToEventReference("event:/bobaStab");
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (SingleMicrogameManager.isGameplayActive)
        {
            //move and flip the sprite based on its direction
            if (isMovingSide)
            {
                if (movingRight)
                {
                    rb.linearVelocityX = speed;
                }
                else
                {
                    rb.linearVelocityX = -speed;
                }
            }
            else
            {
                rb.linearVelocityX = 0;
                rb.linearVelocityY = -speed;
            }
            if (transform.position.y < -0.11f)
            {
                rb.linearVelocityY = 0;
            }
        }
    }

    void Update()
    {
        if (Input.touchCount > 0 && !clicked && SingleMicrogameManager.isGameplayActive)
        {
            clicked = true;
            isMovingSide = false;
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            //change the direction
            movingRight = !movingRight;
        }
        else if (collision.gameObject.CompareTag("Target") && clicked)
        {
            RuntimeManager.PlayOneShot(stabEvent);
            Debug.Log("you win lol");
            halfLid.GetComponent<SpriteRenderer>().sortingOrder = 3;
            fullCup.GetComponent<SpriteRenderer>().sortingOrder = 2;
            SingleMicrogameManager.MicrogameSingleton.triggerMicrogameEnd(true);
        }
        else if (collision.gameObject.CompareTag("Finish") && clicked)
        {
            SingleMicrogameManager.MicrogameSingleton.triggerMicrogameEnd(false);
        }

    }
    

}
