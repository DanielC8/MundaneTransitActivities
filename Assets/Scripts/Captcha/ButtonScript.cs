using TMPro;
using UnityEngine;
using FMODUnity;
using FMOD.Studio;

public class ButtonScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject CapthcaGameManager;

    public CaptchGameManager CaptchGameManager;

    public GameObject squareButton;
    public TextMeshPro textMeshPro;
    private string numberText;
    [SerializeField] private EventReference clickEvent; // sound event
    void Start()
    {
        CaptchGameManager = CapthcaGameManager.GetComponent<CaptchGameManager>();
        textMeshPro = squareButton.GetComponent<TextMeshPro>();
        numberText = textMeshPro.text;
    }

    // Update is called once per frame
    void Update()
    {
       
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        print("There has been a collision in the boxes");
        RuntimeManager.PlayOneShot(clickEvent, transform.position); // plat sound
        if (int.Parse(numberText) == 1)
        {
            CaptchGameManager.ButtonPress1();
        }
        else if (int.Parse(numberText) == 2)
        {
            CaptchGameManager.ButtonPress2();
        }
        else if (int.Parse(numberText) == 3)
        {
            CaptchGameManager.ButtonPress3();
        }
        else if (int.Parse(numberText) == 4)
        {
            CaptchGameManager.ButtonPress4();
        }
        else if (int.Parse(numberText) == 5)
        {
            CaptchGameManager.ButtonPress5();
        }
    }
}
