using Unity.Mathematics;
using UnityEngine;
using FMODUnity;
using FMOD.Studio;

public class WalletDraggableItemPhysicsBased : MonoBehaviour
{
    public Rigidbody2D rb; //set in inspector
    [SerializeField] private float maxDragVelocity = 5f;
    [SerializeField] private EventReference jingleEvent;
    bool isTrue;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        jingleEvent = RuntimeManager.PathToEventReference("event:/chaChing");
        isTrue = true;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (Input.touchCount > 0 && SingleMicrogameManager.isGameplayActive)
        {
            if (isTrue)
            {
                RuntimeManager.PlayOneShot(jingleEvent);
                isTrue = false;
            }
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Stationary || touch.phase == TouchPhase.Moved)
            {
                rb.gravityScale = 0;
                Vector3 touchPos = Camera.main.ScreenToWorldPoint(new Vector3(touch.position.x, touch.position.y, 10));
                /*if (touchPos.y < -0.49f) //bottom of screen cutoff
                {
                    touchPos.y = -0.49f;
                }*/
                if ((touchPos - transform.position).magnitude <3)
                {
                    Vector3 moveVec = (touchPos - this.transform.position)*5.5f; //get pos diff
                    if (moveVec.magnitude > maxDragVelocity*math.max(1,Time.timeScale))
                    { //clamp speed
                        moveVec = moveVec.normalized * maxDragVelocity;
                    }
                    moveVec.z = 10; //just in case
                    rb.linearVelocity = moveVec; //move
                }
                
            }
        }
        else
        {
            rb.gravityScale = 1;
        }
    }
}
