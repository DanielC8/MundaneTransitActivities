using Unity.Mathematics;
using UnityEngine;
using FMOD.Studio;
using FMODUnity;

public class DraggableItemPhysicsBased : MonoBehaviour
{
    public Rigidbody2D rb; //set in inspector
    [SerializeField] private float maxDragVelocity = 5f;

    [SerializeField] private EventReference openEvent;
    public static DraggableItemPhysicsBased dpbSingleton;
    public EventInstance start; // sound
                                // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        if (dpbSingleton)
        {
            Destroy(this);
        }
        else
        {
            dpbSingleton = this;
        }
    }

    void Start()
    {
        openEvent = RuntimeManager.PathToEventReference("event:/doorStuckOpen");
        start = RuntimeManager.CreateInstance(openEvent);
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (Input.touchCount > 0 && SingleMicrogameManager.isGameplayActive)
        {
            
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Stationary || touch.phase == TouchPhase.Moved)
            {
                Vector3 touchPos = Camera.main.ScreenToWorldPoint(new Vector3(touch.position.x, touch.position.y, 10));
                /*if (touchPos.y < -0.49f) //bottom of screen cutoff
                {
                    touchPos.y = -0.49f;
                }*/
                Vector3 moveVec = (touchPos - this.transform.position)*5.5f; //get pos diff
                if (moveVec.magnitude > maxDragVelocity*math.max(1,Time.timeScale))
                { //clamp speed
                    moveVec = moveVec.normalized * maxDragVelocity;
                }
                moveVec.z = 10; //just in case
                rb.linearVelocity = moveVec; //move
            }
        }
        else
        {
            rb.linearVelocity = Vector3.zero;
        }
    }
}
