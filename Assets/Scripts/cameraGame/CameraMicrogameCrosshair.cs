using UnityEngine;
using FMODUnity;
using FMOD.Studio;

public class CameraMicrogameCrosshair : MonoBehaviour
{
    private bool isOnTarget = false;
    [SerializeField] private SpriteRenderer sr;

    [SerializeField] private EventReference photoEvent;
    [SerializeField] private EventReference winEvent;
    [SerializeField] private GameObject winSpriteObj;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        winSpriteObj.SetActive(false);
    }

    // Update is called once per frame
    /*void Update()
    {

    }*/
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Target"))
        {
            isOnTarget = true;
            sr.color = new Color(0, 0, 1, 0.8f);
        }
    }
    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Target"))
        {
            isOnTarget = false;
            sr.color = new Color(1,1,1,0.8f);
        }
    }
    public void attemptToSnapPhoto()
    {
        RuntimeManager.PlayOneShot(photoEvent, transform.position);
        if (isOnTarget && SingleMicrogameManager.isGameplayActive)
        {
            RuntimeManager.PlayOneShot(winEvent, transform.position);
            winSpriteObj.SetActive(true);
            SingleMicrogameManager.MicrogameSingleton.triggerMicrogameEnd(true);
        }
    } 
}
