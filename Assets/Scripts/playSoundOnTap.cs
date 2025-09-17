using FMODUnity;
using UnityEngine;

public class playSoundOnTap : MonoBehaviour
{
    [SerializeField] private EventReference soundEventToPlay;
    [SerializeField] private Collider2D thisCollider;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    void Update()
    {
        if (SingleMicrogameManager.isGameplayActive && Input.touchCount > 0)
        {
            foreach (Touch i in Input.touches)
            {

                if (i.phase == TouchPhase.Began)
                {
                    //Vector2 worldTouchPos = Camera.current.ScreenToWorldPoint(i.position);
                    RaycastHit2D rayThing = Physics2D.GetRayIntersection(Camera.main.ScreenPointToRay(i.position));
                    if (rayThing.collider && rayThing.collider == thisCollider)
                    {
                        RuntimeManager.PlayOneShot(soundEventToPlay);
                        break;
                    }
                }
            }
        }
    }
}
