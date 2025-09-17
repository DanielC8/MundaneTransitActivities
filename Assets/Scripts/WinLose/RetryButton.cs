using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using FMODUnity;
using FMOD.Studio;


public class RetryButton : MonoBehaviour
{
    [SerializeField] private Animator postGameAnimator;
    [SerializeField] private Button thisButton, otherButton;
    [SerializeField] private GameObject sceneLoadDataKeeperPrefab;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    public void retryGame()
    {
        postGameAnimator.SetTrigger("FadeOut");
        thisButton.interactable = false;
        otherButton.interactable = false;
        GameObject dataKeeper = Instantiate(sceneLoadDataKeeperPrefab, null);
        LineInfoTransferBetweenScenes lineInfo = dataKeeper.GetComponent<LineInfoTransferBetweenScenes>();
        lineInfo.selectedLine = GameManager.GMSingleton.subwayLine;
        lineInfo.isEndless = GameManager.GMSingleton.isEndless;
        Invoke("actuallyReloadScene", 0.75f);
        levelMusic.lmSingleton.start.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
        levelMusic.lmSingleton.start.release();
        levelMusic.lmSingleton.start2.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
        levelMusic.lmSingleton.start2.release();

    }
    public void actuallyReloadScene()
    {
        SceneManager.LoadScene(2);
    }
}
