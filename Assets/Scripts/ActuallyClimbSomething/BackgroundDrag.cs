using UnityEngine;
using Unity.Mathematics;
using FMODUnity;
using FMOD.Studio;

public class BackgroundDrag : MonoBehaviour
{
    public float fallSpeed;
    private bool rightPressed; //previous pressings  

    private float timeSinceLastTouch;

    private bool enteredWinZone;
    [SerializeField] private EventReference stepEvent; // sound event
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rightPressed = false;
        timeSinceLastTouch = 0;
        enteredWinZone = false;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (Input.touchCount > 0 && SingleMicrogameManager.isGameplayActive)
        {
            timeSinceLastTouch = 0;
            Touch touch = Input.GetTouch(0);
            Vector3 touchPos = Camera.main.ScreenToWorldPoint(new Vector3(touch.position.x, touch.position.y, 10));
            if (touch.phase == TouchPhase.Moved || touch.phase == TouchPhase.Stationary)
            {
                if ((rightPressed && touchPos.x <= 0) || (!rightPressed && touchPos.x > 0))
                {
                    Vector3 touchDeltaPos = touch.deltaPosition.normalized * 0.5f;
                    /*if (touchPos.y < -0.49f) //bottom of screen cutoff
                    {
                        touchPos.y = -0.49f;
                    }*/
                    transform.position += Vector3.up * touchDeltaPos.y;
                }
            }
            else if (touch.phase == TouchPhase.Ended)
            {
                if ((rightPressed && touchPos.x <= 0) || (!rightPressed && touchPos.x > 0))
                {
                    rightPressed = !rightPressed;
                }

            }
            else if (touch.phase == TouchPhase.Began)
            {
                //add sound here!
                RuntimeManager.PlayOneShot(stepEvent, transform.position);
            }
        }
        else
        {
            timeSinceLastTouch += Time.deltaTime;
            if (timeSinceLastTouch > 0.3f)
            {
                transform.position += Vector3.up * fallSpeed * Time.deltaTime;
                if (transform.position.y > 26.6f)
                {
                    transform.position = new Vector3(transform.position.x, 26.6f, transform.position.z);
                }
                else if (transform.position.y < -70.5f)
                {
                    transform.position = new Vector3(transform.position.x, -70.5f, transform.position.z);
                }
            }
        }

    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && !enteredWinZone)
        {
            enteredWinZone = true;
            SingleMicrogameManager.MicrogameSingleton.triggerMicrogameEnd(true);
        }
    }
}
