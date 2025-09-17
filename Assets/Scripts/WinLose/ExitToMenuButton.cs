using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using FMODUnity;
using FMOD.Studio;

public class ExitToMenuButton : MonoBehaviour
{
    [SerializeField] private Animator postGameAnimator;
    [SerializeField] private Button thisButton, otherButton;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    public void exitToMenu()
    {
        postGameAnimator.SetTrigger("FadeOut");
        thisButton.interactable = false;
        otherButton.interactable = false;
        Invoke("actuallyLoadMenuScene", 0.75f);
        levelMusic.lmSingleton.start.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
        levelMusic.lmSingleton.start.release();
        levelMusic.lmSingleton.start2.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
        levelMusic.lmSingleton.start2.release();

    }
    public void actuallyLoadMenuScene()
    {
        SceneManager.LoadScene("TestLevelScene");
    }
}
