using UnityEngine;
using FMODUnity;
using FMOD.Studio;

public class DuelGameManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public GameObject targetSpawner;
    [SerializeField] public static EventReference clockEvent; // sound
    public static DuelGameManager dgmSingleton;
    public EventInstance start; // sound
    [SerializeField] private Animator anim;
    public TargetSpawnerScript TargetSpawnerScript;

    void Awake()
    {
        if (dgmSingleton)
        {
            Destroy(this);
        }
        else
        {
            dgmSingleton = this;
        }
    }

    void Start()
    {
        TargetSpawnerScript = targetSpawner.GetComponent<TargetSpawnerScript>();
        clockEvent = RuntimeManager.PathToEventReference("event:/clockTick");
        start = RuntimeManager.CreateInstance(clockEvent);

    }

    // Update is called once per frame
    void Update()
    {
        anim.SetBool("isGameplay", SingleMicrogameManager.isGameplayActive);
    }
    
}