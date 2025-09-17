using System;
using UnityEngine;
using FMODUnity;
using FMOD.Studio;

public class CardScript : MonoBehaviour
{
    // Sound events
    [SerializeField] private EventReference winEvent;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public enum Path
    {
        path0 = 0,
        path1 = 1,
        path2 = 2,
        path3 = 3,

        path4 = 4,
        path5 = 5,
        path6 = 6

    }
    public Path pathState;

    public GameObject lightWin;

    private bool reachedEnd;

    void Start()
    {
        reachedEnd = false;
        pathState = Path.path0;
    }

    // Update is called once per frame
    void Update()
    {
        if (pathState == Path.path6 && SingleMicrogameManager.isGameplayActive && !reachedEnd)
        {
            //win
            SingleMicrogameManager.MicrogameSingleton.triggerMicrogameEnd(true);
            
            RuntimeManager.PlayOneShot(winEvent, transform.position); // Plays win sound

            Debug.Log("you won lmao");

            //turn on light
            lightWin.SetActive(true);

            //set reached end
            reachedEnd = true;
        }
    }
}
