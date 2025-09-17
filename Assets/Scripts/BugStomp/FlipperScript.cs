
using UnityEngine;
//using UnityEngine.InputSystem;

public class FlipperScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private Vector2 mousePos;

    //public Mouse mouse;

    private Vector3 touchPos;

    private BoxCollider2D cursorCollision;

    public Rigidbody2D flipperRB;

    void Awake()
    {

        mousePos = new Vector2(0, 0);
        flipperRB = this.gameObject.GetComponent<Rigidbody2D>();
    }


    void Start()
    {
        cursorCollision = GetComponent<BoxCollider2D>();
        //cursorCollision.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        print("The State of GamePlay is: " + SingleMicrogameManager.isGameplayActive);
        if (SingleMicrogameManager.isGameplayActive)
        {
            if (Input.touchCount > 0)//if there is a first input that has started, the the cursors collision will turn on and be able to interact with the rat
            {
                Touch touch = Input.GetTouch(0);
                if (touch.phase == UnityEngine.TouchPhase.Moved)
                {
                    cursorCollision.enabled = true;
                    touchPos = Camera.main.ScreenToWorldPoint(new Vector3(touch.position.x, touch.position.y, 10));


                }
                else if (touch.phase == UnityEngine.TouchPhase.Ended)//after the touch is done then the cursor can no longer collide until it is clicked again
                {
                    //cursorCollision.enabled = false;
                }
                

                transform.position = touchPos;
            }
        }
    }
    
    
}
