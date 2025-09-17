using UnityEngine;
using FMODUnity;
using FMOD.Studio;
//using UnityEngine.InputSystem;


public class DrawScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private Vector2 mousePos;

    //public Mouse mouse;

    private Vector3 touchPos;

    private CircleCollider2D cursorCollision;

    public GameObject marker;

    public GameObject marker2;

    public GameObject DrawGameManager;

    private int markerCounter;
    [SerializeField] private EventReference markerEvent; // sound event

    void Awake()
    {

        mousePos = new Vector2(0, 0);
    }


    void Start()
    {
        cursorCollision = GetComponent<CircleCollider2D>();
        cursorCollision.enabled = false;
        markerCounter = 0;
    }

    // Update is called once per frame
    void Update()
    {

        if (SingleMicrogameManager.isGameplayActive)
        {
            if (Input.touchCount > 0)//if there is a first input that has started, the the cursors collision will turn on and be able to interact with the rat
            {
                Touch touch = Input.GetTouch(0);
                if (touch.phase == UnityEngine.TouchPhase.Moved)
                {
                    if (markerCounter == 0)
                    {
                        Instantiate(marker2, this.gameObject.transform.position, transform.rotation, SingleMicrogameManager.MicrogameSingleton.transform);
                        markerCounter = 1;
                    }
                    else if (markerCounter <= 1)
                    {
                        Instantiate(marker, this.gameObject.transform.position, transform.rotation, SingleMicrogameManager.MicrogameSingleton.transform);
                    }
                    cursorCollision.enabled = true;
                    touchPos = Camera.main.ScreenToWorldPoint(new Vector3(touch.position.x, touch.position.y, 10));
                }
                else if (touch.phase == UnityEngine.TouchPhase.Ended)//after the touch is done then the cursor can no longer collide until it is clicked again
                {
                    cursorCollision.enabled = false;
                }
                else if (touch.phase == UnityEngine.TouchPhase.Began)
                {
                    RuntimeManager.PlayOneShot(markerEvent, transform.position);
                }

                transform.position = touchPos;
            }
        }
    }
    
    
}
