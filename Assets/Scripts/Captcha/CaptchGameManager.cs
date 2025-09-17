using TMPro;
using UnityEngine;
using UnityEngine.UI;
using FMODUnity;
using FMOD.Studio;

public class CaptchGameManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public GameObject spriteSpawner;

    public SpriteSpawner SpriteSpawner;

    public GameObject button1;

    public GameObject button2;

    public GameObject button3;

    public GameObject button4;

    public GameObject button5;

    public GameObject[] buttonArray;

    public TextMeshProUGUI buttonText;
    [SerializeField] private SpriteRenderer faceSR;
    [SerializeField] private Sprite smileSprite;

    public GameObject frown;
    public int buttonNumber;

    private bool win;

    [SerializeField] private EventReference winEvent; // sound event

    void Awake()
    {
        buttonArray = new GameObject[] { button1, button2, button3, button4, button5 };
    }
    void Start()
    {

        frown.SetActive(false);
        {
            
        }
        SpriteSpawner = SpriteSpawner.GetComponent<SpriteSpawner>();


    }

    // Update is called once per frame
    void Update()
    {
        
        
    }

    public void ButtonPress1()
    {
        buttonNumber = 1;




        if (SpriteSpawner.questionPicker == buttonNumber)
        {
            print("yes");
            SingleMicrogameManager.MicrogameSingleton.triggerMicrogameEnd(true);
            faceSR.sprite = smileSprite;
            RuntimeManager.PlayOneShot(winEvent, transform.position); // play sound
        }
        else
        {
            print("no)");
            frown.SetActive(true);
            SingleMicrogameManager.MicrogameSingleton.triggerMicrogameEnd(false);
            
        }
    }
    public void ButtonPress2()
    {
        buttonNumber = 2;




        if (SpriteSpawner.questionPicker == buttonNumber)
        {
            print("yes");
            SingleMicrogameManager.MicrogameSingleton.triggerMicrogameEnd(true);
            faceSR.sprite = smileSprite;
            RuntimeManager.PlayOneShot(winEvent, transform.position); // play sound
        }
        else
        {
            frown.SetActive(true);
            SingleMicrogameManager.MicrogameSingleton.triggerMicrogameEnd(false);
        }
    }
    public void ButtonPress3()
    {
        buttonNumber = 3;




        if (SpriteSpawner.questionPicker == buttonNumber)
        {
            print("yes");
            SingleMicrogameManager.MicrogameSingleton.triggerMicrogameEnd(true);
            faceSR.sprite = smileSprite;
            RuntimeManager.PlayOneShot(winEvent, transform.position); // play sound
        }
        else
        {
            frown.SetActive(true);
            SingleMicrogameManager.MicrogameSingleton.triggerMicrogameEnd(false);
        }
        
    }
    public void ButtonPress4()
    {
        buttonNumber = 4;




        if (SpriteSpawner.questionPicker == buttonNumber)
        {
            print("yes");
            SingleMicrogameManager.MicrogameSingleton.triggerMicrogameEnd(true);
            faceSR.sprite = smileSprite;
            RuntimeManager.PlayOneShot(winEvent, transform.position); // play sound
        }
        else
        {
            frown.SetActive(true);
            SingleMicrogameManager.MicrogameSingleton.triggerMicrogameEnd(false);
        }
        
    }
    public void ButtonPress5()
    {
        buttonNumber = 5;




        if (SpriteSpawner.questionPicker == buttonNumber)
        {
            print("yes");
            SingleMicrogameManager.MicrogameSingleton.triggerMicrogameEnd(true);
            faceSR.sprite = smileSprite;
            RuntimeManager.PlayOneShot(winEvent, transform.position); // play sound
        }
        else
        {
            frown.SetActive(true);
            SingleMicrogameManager.MicrogameSingleton.triggerMicrogameEnd(false);
        }
        
    }
    
}
