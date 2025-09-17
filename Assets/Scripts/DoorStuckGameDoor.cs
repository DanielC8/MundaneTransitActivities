using FMODUnity;
using UnityEngine;
using FMOD.Studio;

public class DoorStuckGameDoor : MonoBehaviour
{
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private bool isLeftSideDoor;
    public static bool otherDoorOpen = false;
    private float forceIntensity = 0.5f;
    public static bool hasWon = false;
    public Animator anim;
    [SerializeField] private EventReference openEvent;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //openEvent = RuntimeManager.PathToEventReference("event:/doorStuckOpen");
        rb.simulated = true;
        hasWon = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (!hasWon) rb.AddForce((isLeftSideDoor ? Vector2.right : Vector2.left) * Time.deltaTime * forceIntensity);
        else rb.simulated = false;
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (SingleMicrogameManager.isGameplayActive)
        {
            if (otherDoorOpen)
            {
                anim.SetTrigger("gameWin");
                SingleMicrogameManager.MicrogameSingleton.triggerMicrogameEnd(true);
                hasWon = true;
                // DraggableItemPhysicsBased.dpbSingleton.start.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
                // DraggableItemPhysicsBased.dpbSingleton.start.release();
                
            }
            else
            {
                otherDoorOpen = true;
            }
        }
    }
    void OnTriggerExit2D(Collider2D collision)
    {
        if (SingleMicrogameManager.isGameplayActive) {
            if (otherDoorOpen)
            {
                otherDoorOpen = false;
            }
            else
            {
                Debug.LogWarning("somehow we left the trigger zone without having that bool set true?");
            }
        }
    }
}
