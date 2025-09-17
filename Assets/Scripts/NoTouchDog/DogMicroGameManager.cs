using UnityEngine;

public class DogMicroGameManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    //public GameObject targetSpawner;

    //public TargetSpawnerScript TargetSpawnerScript;

    //public GameObject cursor;

    public CursorScript CursorScript;

    private bool dontRepeat;
    [SerializeField] private Animator anim;
    void Start()
    {
        //TargetSpawnerScript = targetSpawner.GetComponent<TargetSpawnerScript>();
        //CursorScript = cursor.GetComponent<CursorScript>();
        dontRepeat = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.touchCount > 0 && dontRepeat == false && SingleMicrogameManager.isGameplayActive)
        {
            anim.SetTrigger("DogPet");
            print("You lost");
            SingleMicrogameManager.MicrogameSingleton.triggerMicrogameEnd(false);
            dontRepeat = true;

        }
    }
    
}
