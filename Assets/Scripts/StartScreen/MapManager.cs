using System.Collections;
using TMPro;
using UnityEngine;

public class MapManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public GameObject[] linesOnMap;
    //public string[] lineNames;
    public SubwayLine[] subwayLines;

    public TextMeshProUGUI lineText;

    private int currIndex;

    public bool isEndless;

    public SubwayLine endlessLine;
    [SerializeField] private GameObject endlessModeCheckbox;

    void Start()
    {
        currIndex = 0;
        isEndless = false;
    }

    public void LoadDefault()
    {
        linesOnMap[currIndex].GetComponent<Animator>().SetBool("selected", true);
        endlessModeCheckbox.SetActive(subwayLines[currIndex].canPlayEndless);
    }

    // Update is called once per frame
    void Update()
    {

    }


    public void NextLevel()
    {
        if (currIndex < subwayLines.Length)
        {
            Debug.Log("next");
            StartCoroutine("phaseOutLevel", currIndex);
            currIndex += 1;
            if (currIndex == subwayLines.Length)
            {
                for (int i = 0; i < linesOnMap.Length; i++)
                {
                    StartCoroutine("phaseInLevel", i);
                }
                lineText.text = "Endless Shuffle";
                endlessModeCheckbox.SetActive(false);
            }
            else
            {
                lineText.text = subwayLines[currIndex].lineName;
                StartCoroutine("phaseInLevel", currIndex);
                endlessModeCheckbox.SetActive(subwayLines[currIndex].canPlayEndless);
            }
            
            
        }
    }

    public void PrevLevel()
    {
        if (currIndex > 0)
        {
            Debug.Log("prev");

            if (currIndex == subwayLines.Length)
            {
                for (int i = 0; i < linesOnMap.Length; i++)
                {
                    StartCoroutine("phaseOutLevel", i);
                }
            }
            else
            {
                StartCoroutine("phaseOutLevel", currIndex);
            }
            currIndex -= 1;
            lineText.text = subwayLines[currIndex].lineName;
            StartCoroutine("phaseInLevel", currIndex);
            endlessModeCheckbox.SetActive(subwayLines[currIndex].canPlayEndless);
        }

    }



    IEnumerator phaseInLevel(int index)
    {
        linesOnMap[index].GetComponent<Animator>().SetBool("selected", true);
        yield return null;
    }

    IEnumerator phaseOutLevel(int index)
    {
        linesOnMap[index].GetComponent<Animator>().SetBool("selected", false);
        yield return null;
    }

    public int GetLevel()
    {
        return currIndex + 1;
    }
    public SubwayLine getSelectedSubwayLine()
    {
        if (currIndex < subwayLines.Length)
        {
            return subwayLines[currIndex];
        }
        else
        {
            return endlessLine;
        }
        
    }

    public void PlayLevel()
    {
        LineInfoTransferBetweenScenes.lineInfoSingleton.loadTrainGameplayScene(getSelectedSubwayLine(), isEndless);
    }

    public void ToggleEndless()
    {
        isEndless = !isEndless;
        Debug.Log(isEndless);
    }


}
