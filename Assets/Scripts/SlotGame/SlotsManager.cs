using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SocialPlatforms;
using FMODUnity;
using FMOD.Studio;

public class SlotsManager : MonoBehaviour
{
    //times for each of the slots

    public GameObject[] itemGenerators;


    [SerializeField] private static EventReference spinEvent; // sound
    public static SlotsManager smSingleton;
    public EventInstance start; // sound

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void Awake()
    {
        if (smSingleton)
        {
            Destroy(this);
        }
        else
        {
            smSingleton = this;
        }
    }

    void Start()
    {
        spinEvent = RuntimeManager.PathToEventReference("event:/slotSpin");
        start = RuntimeManager.CreateInstance(spinEvent);
    }

    // Update is called once per frame
    void Update()
    {
    }

    public void PullMachine()
    {
        for (int i = 0; i < itemGenerators.Length; i++)
        {
            itemGenerators[i].GetComponent<ItemGenerator>().pulled = true;
        }
        start.setParameterByName("isDoneSlotMachine", 0);
        start.start();
        StartCoroutine("StaggeredEnd");
    }

    IEnumerator StaggeredEnd()
    {
        yield return new WaitForSeconds(3);
        itemGenerators[0].GetComponent<ItemGenerator>().done = true;
        yield return new WaitForSeconds(0.6f);
        itemGenerators[1].GetComponent<ItemGenerator>().done = true;
        yield return new WaitForSeconds(0.6f);
        itemGenerators[2].GetComponent<ItemGenerator>().done = true;
        CheckTheSame();
        start.setParameterByName("isDoneSlotMachine", 1);
    }

    private void CheckTheSame()
    {
        bool allSame = itemGenerators[0].GetComponent<ItemGenerator>().randomIndex == itemGenerators[2].GetComponent<ItemGenerator>().randomIndex &&
        itemGenerators[1].GetComponent<ItemGenerator>().randomIndex == itemGenerators[2].GetComponent<ItemGenerator>().randomIndex;
    }
    private void OnDestroy()
    {
        start.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
    }
}
