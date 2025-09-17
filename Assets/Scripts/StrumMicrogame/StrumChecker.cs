using UnityEngine;
using FMODUnity;
using FMOD.Studio;

public class StrumChecker : MonoBehaviour
{
    [SerializeField] private Collider2D holdZone, strumZone;
    private bool isHolding = false;
    private bool isStrumming = false;
    [SerializeField] private Animator anim;
    [SerializeField] private SpriteRenderer fretHand;
    [SerializeField] private EventReference strumEvent;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        strumEvent = RuntimeManager.PathToEventReference("event:/guitarStrum");
    }

    // Update is called once per frame
    void Update()
    {
        if (SingleMicrogameManager.isGameplayActive && !isStrumming)
        {
            foreach (Touch i in Input.touches)
            {
                
                if (i.phase != TouchPhase.Ended && i.phase != TouchPhase.Canceled)
                {
                    //Vector2 worldTouchPos = Camera.current.ScreenToWorldPoint(i.position);
                    RaycastHit2D rayThing = Physics2D.GetRayIntersection(Camera.main.ScreenPointToRay(i.position));
                    if (rayThing.collider)
                    {
                        //Debug.LogError("we got a touch");
                        if (rayThing.collider == holdZone)
                        {
                            isHolding = true;
                            fretHand.enabled = (true);
                           // Debug.LogError("Held");
                        }
                        if (rayThing.collider == strumZone && i.phase == TouchPhase.Moved)//for strum pt
                        {
                            isStrumming = true;
                            
                           // Debug.LogError("strummed");
                        }
                        if (isHolding && isStrumming)
                        {
                            anim.SetBool("strum", true);
                            RuntimeManager.PlayOneShot(strumEvent, transform.position);
                            SingleMicrogameManager.MicrogameSingleton.triggerMicrogameEnd(true);
                            break; //remove redundant iterations
                        }
                    }
                }
            }
            if (!isHolding)
            {
                fretHand.enabled = (false);
            }
            //if (!isStrumming)
            //{
            //    anim.SetBool("strum", false);
            //}
            isHolding = false; //by resetting it every frame, you have to do both at once
            isStrumming = false;
        }
    }
    
}
