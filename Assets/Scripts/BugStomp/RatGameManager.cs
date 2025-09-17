using System;
using UnityEngine;

public class RatGameManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private bool hasDOneTheTHing;
    
    public int ratDeathCount;
    public Animator floorAnimator;
    public int ratcount;
    void Start()
    {
        hasDOneTheTHing = false;
        
    }

    // Update is called once per frame
    void Update()
    {
        
        if (ratDeathCount >= ratcount && !hasDOneTheTHing)
        {
            floorAnimator.SetTrigger("clean");
            hasDOneTheTHing = true;
            SingleMicrogameManager.MicrogameSingleton.triggerMicrogameEnd(true);

        }
    }
}
