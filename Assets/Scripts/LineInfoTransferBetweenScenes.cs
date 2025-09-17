using UnityEngine;
using UnityEngine.SceneManagement;

public class LineInfoTransferBetweenScenes : MonoBehaviour
{
    public static LineInfoTransferBetweenScenes lineInfoSingleton;
    public SubwayLine selectedLine;
    public int gameplayScene; //set in inspector
    public bool isEndless = false;
    public bool isTutorialMode = false;
    void Awake()
    {
        if (lineInfoSingleton)
        {
            Debug.LogWarning("there can only be one line info singleton");
            Destroy(this.gameObject);
        }
        else
        {
            lineInfoSingleton = this;
            DontDestroyOnLoad(this.gameObject);
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public void loadTrainGameplayScene(SubwayLine selectedLine2, bool isEndlessEnabled)
    {
        selectedLine = selectedLine2;
        isEndless = isEndlessEnabled || selectedLine2.lineName == "Endless Shuffle"; //must play endless if you select shuffle
        isTutorialMode = selectedLine.lineIndex == -1;
        SceneManager.LoadScene(gameplayScene);
        //TODO: maybe make this a coroutine, to allow for scene transition animations and delay and whatever

    }
}
