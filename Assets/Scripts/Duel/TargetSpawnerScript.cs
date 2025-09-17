using System.Collections;

using UnityEngine;
using FMODUnity;
using FMOD.Studio;
using System;

public class TargetSpawnerScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private int counter1;

    private int killTimer;

    private int duelNumber;

    public GameObject target;
    [NonSerialized] public bool hasLost, hasWon = false;

    private GameObject[] targets;

    public int win;

    public GameObject op;

    public GameObject opFire;

    public GameObject opWin;
    [SerializeField] private EventReference clickEvent; // sound event
    [SerializeField] private EventReference shootEvent; // sound event
    
    void Start()
    {
        counter1 = 0;
        duelNumber = UnityEngine.Random.Range(150, 301); //3s to 6s
    }

    // Update is called once per frame
    void Update()
    {

    }

    void FixedUpdate()
    {
        if (SingleMicrogameManager.isGameplayActive)
        {
            counter1 += 1;
            //print(killTimer);
            if (counter1 < duelNumber && counter1 > 75)//1.5s safety time
            {
                if (Input.touchCount > 0 && SingleMicrogameManager.isGameplayActive == true)
                {
                    StartCoroutine(OpWin());
                }
            }
            if (counter1 == duelNumber && !hasLost)
            {
                Instantiate(target, this.gameObject.transform.position, transform.rotation, SingleMicrogameManager.MicrogameSingleton.transform);
                //TODO janani/fmod stop clock ticking bc target appears
                killTimer = 1;
            }
            if (killTimer >= 1 && killTimer < 78) //1.5s plus a handful of ms for fairness
            {
                killTimer += 1;
            }
            if (killTimer == 78 && !hasWon)
            {
                StartCoroutine(OpWin());

                targets = GameObject.FindGameObjectsWithTag("Target");
                foreach (GameObject targetObject in targets)
                {
                    Destroy(targetObject);


                }



            }
        }

    }
    IEnumerator OpWin()
    {
        if (!hasLost)
        {
            hasLost = true;
            //stop clock ticking
            DuelGameManager.dgmSingleton.start.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
            //play "click" sound
            RuntimeManager.PlayOneShot(clickEvent, transform.position);
            yield return new WaitForSeconds(1f);
            //fire sound
            RuntimeManager.PlayOneShot(shootEvent, transform.position);

            op.SetActive(false);
            opFire.SetActive(true);
            opWin.SetActive(true);
            if (SingleMicrogameManager.MicrogameSingleton != null)
            {
                SingleMicrogameManager.MicrogameSingleton.triggerMicrogameEnd(false);
            }

            yield return new WaitForSecondsRealtime(0.1f);
        }
    }
    
}
