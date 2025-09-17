using UnityEngine;
using FMODUnity;
using FMOD.Studio;

public class levelMusic : MonoBehaviour
{

    [SerializeField] public static EventReference levelEvent; // sound
    [SerializeField] public static EventReference loseEvent; // sound
    [SerializeField] public static EventReference tuEvent; // sound

    public static levelMusic lmSingleton;
    public EventInstance start; // sound
    public EventInstance start2; // sound
    public EventInstance start3; // sound

    void Awake()
    {
        if (lmSingleton)
        {
            Destroy(this);
        }
        else
        {
            lmSingleton = this;
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        levelEvent = RuntimeManager.PathToEventReference("event:/levelMusic");
        loseEvent = RuntimeManager.PathToEventReference("event:/levelMusic 2");
        tuEvent = RuntimeManager.PathToEventReference("event:/levelMusic 3");
        start = RuntimeManager.CreateInstance(levelEvent);
        start2 = RuntimeManager.CreateInstance(loseEvent);
        start3 = RuntimeManager.CreateInstance(tuEvent);
        start.start();
        start2.start();
        start3.start();
    }

    // Update is called once per frame
    void Update()
    {
        start2.setParameterByName("lose", 0);
        start3.setParameterByName("tuOrNo", 0);
        if (GameManager.GMSingleton.isTutorialMode)
        {
            start3.setParameterByName("tuOrNo", 1);
            start.setParameterByName("isGameplayActive", 0);
        }
        else if (SingleMicrogameManager.isGameplayActive)
        {
            if (SingleMicrogameManager.MicrogameSingleton.FMOD_MicrogameIndex == 3)
            {
                start.setParameterByName("isGameplayActive", 0);
            }
            else
            {
                start.setParameterByName("isGameplayActive", 1);
            }
        }
        else
        {
            if (!GameManager.GMSingleton.hasWonLastMicrogame)
            {
                start.setParameterByName("isGameplayActive", 0);
                start2.setParameterByName("lose", 1);
            }
            else
            {
                start.setParameterByName("isGameplayActive", 2);
            }

        }
    }
}
