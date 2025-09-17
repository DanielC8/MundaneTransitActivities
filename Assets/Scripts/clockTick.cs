using UnityEngine;
using FMODUnity;
using FMOD.Studio;

public class clockTick : MonoBehaviour
{

    private bool hasStarted;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        hasStarted = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (SingleMicrogameManager.isGameplayActive)
        {
            if (!hasStarted)
            {
                DuelGameManager.clockEvent = RuntimeManager.PathToEventReference("event:/clockTick");
                DuelGameManager.dgmSingleton.start = RuntimeManager.CreateInstance(DuelGameManager.clockEvent);
                DuelGameManager.dgmSingleton.start.start();
                hasStarted = true;
            }
        }
    }
}
