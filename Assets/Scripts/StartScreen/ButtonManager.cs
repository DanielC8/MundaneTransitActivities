using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using FMODUnity;
using FMOD.Studio;


public class ButtonManager : MonoBehaviour
{
    public GameObject startUI;
    public GameObject levelUI;
    public GameObject map;

    private Animator cutsceneAnimator;
    public Animator fadeAnimator;

    private bool startLoaded;

    private bool startDoneLoaded;

    private bool levelLoaded;

    // sound stuff
    [SerializeField] private EventReference cutsceneEvent; // sound
    public static ButtonManager bmSingleton;
    public EventInstance start; // sound

    void Awake()
    {
        if (bmSingleton)
        {
            Destroy(this);
        }
        else
        {
            bmSingleton = this;
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startLoaded = false;
        levelLoaded = false;
        cutsceneAnimator = GameObject.Find("Cutscene").GetComponent<Animator>();
        cutsceneEvent = RuntimeManager.PathToEventReference("event:/cutscene");
        start = RuntimeManager.CreateInstance(cutsceneEvent);
        start.start();
    }

    // Update is called once per frame
    void Update()
    {

        if (!startLoaded && cutsceneAnimator.GetCurrentAnimatorStateInfo(0).IsName("CutsceneDone"))
        {
            StartCoroutine(LoadStartUI());
            startLoaded = true;
        }
        else if (!startLoaded && Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Began)
            {
                cutsceneAnimator.SetTrigger("skipped");
                StartCoroutine(LoadStartUI());
                startLoaded = true;
            }
        }
        else if (startDoneLoaded && !levelLoaded && Input.touchCount > 0)
        {
            StartCoroutine("OpenLevelSelect");
            levelLoaded = true;
        }
        
    }

    IEnumerator OpenLevelSelect()
    {
        yield return new WaitForSeconds(1);
        startUI.SetActive(false);
        map.SetActive(true);
        map.GetComponent<Animator>().SetTrigger("moveUp");
        cutsceneAnimator.SetTrigger("levelSelect");
        StartCoroutine("LoadLevelUI");

    }

    IEnumerator LoadLevelUI()
    {
        yield return new WaitForSeconds(1);
        GameObject.Find("MapManager").GetComponent<MapManager>().LoadDefault();
        levelUI.SetActive(true);

    }

    public void Exit()
    {
        Application.Quit();
    }

    IEnumerator LoadStartUI()
    {
        start.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT); // releases eventIstance
        start.release(); // releases eventIstance
        fadeAnimator.SetTrigger("cutsceneEnd");
        yield return new WaitForSeconds(0.5f);
        startUI.SetActive(true);
        startDoneLoaded = true;
    }
}
