using Unity.VisualScripting;
using UnityEngine;
using FMODUnity;
using FMOD.Studio;

public class VendingMachineGameManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public bool cardSwiped;
    public bool buttonPressed;

    public bool win;
    [SerializeField] private EventReference winEvent;
    [SerializeField] private Animator anim;
    
    void Start()
    {
        win = false;
    }

    // Update is called once per frame
    void Update()
    {

        if (cardSwiped && buttonPressed && win == false)
        {
            SingleMicrogameManager.MicrogameSingleton.triggerMicrogameEnd(true);
            anim.SetTrigger("Punch");
            win = true;
            RuntimeManager.PlayOneShot(winEvent, transform.position);
        }
    }
}
