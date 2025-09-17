using Unity.Mathematics;
using UnityEngine;

public class RigidbodyDraggableObjectType2 : MonoBehaviour
{
    public Rigidbody2D rb; //set in inspector
    [SerializeField] private Collider2D thisCollider;
    [SerializeField] private float maxDragVelocity = 5f;
    [SerializeField] private bool haltMotionWhenNotDragged = false;
   
    void FixedUpdate()
    {
        if (rb.simulated)
        {
            if (Input.touchCount > 0 && SingleMicrogameManager.isGameplayActive)
            {
                foreach (Touch i in Input.touches)
                {

                    if (i.phase != TouchPhase.Ended && i.phase != TouchPhase.Canceled)
                    {
                        //Vector2 worldTouchPos = Camera.current.ScreenToWorldPoint(i.position);
                        RaycastHit2D rayThing = Physics2D.GetRayIntersection(Camera.main.ScreenPointToRay(i.position));
                        if (rayThing.collider && rayThing.collider == thisCollider)
                        {
                            Vector3 touchPos = Camera.main.ScreenToWorldPoint(new Vector3(i.position.x, i.position.y, this.transform.position.z));

                            Vector3 moveVec = (touchPos - this.transform.position) * 6f; //get pos diff
                            if (moveVec.magnitude > maxDragVelocity * math.max(1, Time.timeScale))
                            { //clamp speed
                                moveVec = moveVec.normalized * maxDragVelocity * math.max(1, Time.timeScale);
                            }
                            moveVec.z = this.transform.position.z; //just in case
                            rb.linearVelocity = moveVec; //move
                            break; //so you stop iterating
                        }
                    }
                }
            }
            else if (haltMotionWhenNotDragged)
            {
                rb.linearVelocity = Vector3.zero;
            }
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
