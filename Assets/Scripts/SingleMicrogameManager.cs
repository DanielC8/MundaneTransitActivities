using System;
using System.Collections;
using UnityEngine;
using FMODUnity;
using FMOD.Studio;

public class SingleMicrogameManager : MonoBehaviour
{
    
    public enum MicrogameInputType { oneFinger, motion, twoFinger, wildCard };

    //only one microgame should be loaded at a time, so singleton behavior
    public static SingleMicrogameManager MicrogameSingleton;
    private bool currentWinState;
    //public static bool isTutorialMode = false;
    public bool getCurrentWinState() { return currentWinState; }
    //getter for public, setter is by ending the microgame,using triggerMicrogameEnd()
    [Header("Individual Microgame Settings")]
    //ALWAYS REMEMBER TO SET THESE IN THE INSPECTOR

    public string gameStartWord = "placholder!"; //global microgame/transition manager uses this 
    public float baseTimer = 7f; //note, this is for how fast the timer should be on 1x speed. measured in seconds.
    public float endAnimTimer = 1.5f; //this is for how long the timer should shorten to when you complete the level, to show the end animation. measured in seconds.
    [SerializeField] private bool defaultWinState = false; //set to true for gamesw where you win by surviving until the timer runs out.
    public bool isFinalMicrogame = false;
    public int FMOD_MicrogameIndex, lineIndex; //SET THESE IN THE INSPECTOR FOR JANANI
                                               //line 0 = tutorial, staten island
                                               // line 1 = yellow line ig
    public SubwayLine subwayLine;
    // for microgame index we may want a betterr way to track them
    
    public MicrogameInputType inputType;
    [SerializeField] private bool IRememberedToSetTheSettings = false; //human error check

    //public things that aren't settings:
    [Header("non settings, no need to touch")]
    public static bool isGameplayActive = false;
    [NonSerialized] public float timeLeft;
    private bool hasAlreadySetWinState = false; //used to make sure you can't lose after winning or vice versa
    void Awake()
    {
        if (!IRememberedToSetTheSettings)
        {
            Debug.LogError("YOU FORGOT TO SET THE MICROGAME SETTINGS FOR THIS ONE. CHANGE THAT.");
        }
        if (MicrogameSingleton && MicrogameSingleton != this)
        {
            Debug.LogError("ERROR: attempted to load a microgame with another already loaded! deleting this microgame: " + this.gameObject.name);
            Destroy(this.gameObject);
        }
        else
        {
            MicrogameSingleton = this;
            if (subwayLine) { lineIndex = subwayLine.lineIndex; }
            isGameplayActive = false;
            timeLeft = baseTimer;
            FMODUnity.RuntimeManager.StudioSystem.setParameterByName("microgameIndex", FMOD_MicrogameIndex);
            currentWinState = defaultWinState;

        }
    }

    // Update is called once per frame
    void Update()
    {
        //float thisVar;
        Debug.Log(isGameplayActive);
        // Debug.Log(start.getParameterByName("isGameplayActive", out thisVar));
    }
    IEnumerator timerCoroutine()
    {
        GameManager.GMSingleton.trainTimerAnim.SetBool("AreDoorsOpen", true);
        while (isGameplayActive)
        { 
            timeLeft -= Time.deltaTime;
            GameManager.GMSingleton.trainTimerAnim.SetFloat("MicrogameTimer", timeLeft);
            isGameplayActive = timeLeft >= 0;
            yield return new WaitForEndOfFrame();
        }
        hasAlreadySetWinState = true;
        GameManager.GMSingleton.trainTimerAnim.SetBool("AreDoorsOpen", false);
        GameManager.GMSingleton.trainTimerAnim.SetFloat("MicrogameTimer", 20);
        GameManager.GMSingleton.endLastMicrogame();
        yield break;
    }
    
    public void setupMicrogame()
    {
        //this may have to be a coroutine
        //also we may have to do inheritance thingies to allow each microgame to do its own setup
        Debug.Log("if this appeaers in the log, this means the setupMicrogame() method is still redundant and should pro0bably be removed entirely if it's near finals");
    }

    public void startMicrogame()
    {
        timeLeft = baseTimer;
        isGameplayActive = true;
        StartCoroutine(timerCoroutine());
        
    }
    public void shortenTimerForEndAnim()
    {
        timeLeft = Mathf.Min(timeLeft, endAnimTimer);
    }
    //we can also make a generic shortenTimer if needed
    public void triggerMicrogameEnd(bool didPlayerWin) // shortens the timer and sets the necessary values for the microgame having ended. 
                                                       // DOES NOT ACTUALLY END THE MICROGAME. THE MICROGAME ONLY ACTUALLY ENDS WHEN THE TIMER ENDS
                                                       // for microgames where you win by running out the timer, calling this method is unnecessary
                                                       // also this DOES NOT have any effect on IsGameplayActive, nor does isGameplayActive affect this 
    {
        if (!hasAlreadySetWinState) //detecting if victory state has already changed before
        {
            if (didPlayerWin != defaultWinState)
            {
                Debug.Log("Microgame end triggred, victory state " + didPlayerWin);
                currentWinState = didPlayerWin;
            }
            else
            {
                Debug.Log("redundant use of TriggerMicrogameEnd-you set the victory state to the same as default. shortening timer regardless");
                //return; //commented out so timer can still shorten
            }
            //Debug.Log("did player win? " + currentWinState);
            hasAlreadySetWinState = true;
            shortenTimerForEndAnim();
        }
        else
        {
            Debug.LogWarning("WARN: attempted to set microgame victory state more than once in a single game, ignoring.");
            return;
        }
    }
}
