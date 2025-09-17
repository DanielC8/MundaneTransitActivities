using UnityEngine;
using FMODUnity;
using FMOD.Studio;

public class SlotController : MonoBehaviour
{
    public GameObject SlotManager;
    public float returnSpeed;
    bool done;
    [SerializeField] private EventReference pullEvent;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        done = false;
        pullEvent = RuntimeManager.PathToEventReference("event:/slotPull");
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.touchCount > 0 && !done)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Began)
            {
                RuntimeManager.PlayOneShot(pullEvent, transform.position);
            }
            else if (touch.phase == TouchPhase.Stationary || touch.phase == TouchPhase.Moved)
            {
                Vector3 touchPos = Camera.main.ScreenToWorldPoint(new Vector3(touch.position.x, touch.position.y, 10));
                if ((touchPos - transform.position).magnitude < 1)
                {
                    if (touchPos.y < -2.6f)
                    {
                        touchPos.y = -2.6f;
                        done = true;
                        SlotManager.GetComponent<SlotsManager>().PullMachine();
                        SingleMicrogameManager.MicrogameSingleton.triggerMicrogameEnd(true);

                    }
                    else if (touchPos.y > 2.39f)
                    {
                        touchPos.y = 2.39f;
                    }
                    transform.position = new Vector3(transform.position.x, touchPos.y, transform.position.z);
                }
            }
            else
            {
                //stop the touching sound and play the moving back sound
                transform.position += Vector3.up * returnSpeed * Time.deltaTime;
                if (transform.position.y > 2.39f)
                {
                    transform.position = new Vector3(transform.position.x, 2.39f, transform.position.z);
                }

            }
        }
        else
        {
            transform.position += Vector3.up * returnSpeed * Time.deltaTime;
            if (transform.position.y > 2.39f)
            {
                transform.position = new Vector3(transform.position.x, 2.39f, transform.position.z);
            }

        }
    }
    
}
