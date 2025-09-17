using UnityEngine;
using FMODUnity;
using FMOD.Studio;

public class CardAnim : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    Animator cutsceneAnimator;

    GameObject card;

    // sound stuff
    [SerializeField] private EventReference walkEvent; // sound
    public EventInstance start1; // sound
    [SerializeField] private EventReference dingEvent; // sound
    public EventInstance start2; // sound
    private bool playDing = true;

    void Start()
    {
        cutsceneAnimator = GameObject.Find("Cutscene").GetComponent<Animator>();
        card = GameObject.Find("Card");
        //start walking noise
        walkEvent = RuntimeManager.PathToEventReference("event:/cutscene/steps");
        start1 = RuntimeManager.CreateInstance(walkEvent);
        dingEvent = RuntimeManager.PathToEventReference("event:/cutscene/ding");
        start2 = RuntimeManager.CreateInstance(dingEvent);
        start1.start();
    }

    // Update is called once per frame
    void Update()
    {
        if (cutsceneAnimator.GetCurrentAnimatorStateInfo(0).IsName("Cutscene2") && gameObject.activeSelf)
        {
            //card noise
            if (playDing)
            {
                //stop walking noise
                start1.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
                start1.release();
                start2.start();
                start2.release();
                playDing = false;
            }
            card.SetActive(true);
        }
        else
        {
            card.SetActive(false);
        }
    }
}
