using System.Collections;
using System.ComponentModel;
using Unity.VisualScripting;
using UnityEngine;
using FMODUnity;
using FMOD.Studio;

public class RatScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject bug;

    private Vector2 direction;

    private Vector2 directionSaved;

    private Touch touch;

    private int xCord;

    private int yCord;

    public GameObject ratGameManager;

    public RatGameManager RatGameManager;

    //sound events
    [SerializeField] private EventReference squishEvent;

    void Awake()
    {
        xCord = Random.Range(-5, 6);
        yCord = Random.Range(-3, 6);
        direction = new Vector2(1, 1);


        

    }

    void Start()
    {
        transform.eulerAngles = direction;
        RatGameManager = ratGameManager.GetComponent<RatGameManager>();
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(direction * Time.deltaTime * 6); //handles actual movement of rat
        
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        directionSaved = direction;
        Vector2 normal = collision.GetContact(0).normal; //creates the reflection bouncing effect off the walls
        Vector2 reflected = Vector3.Reflect(direction, normal);
        direction = Vector3.Normalize(reflected);
        StartCoroutine(ChangeAngle());




        if (collision.gameObject.CompareTag("Cursor")) //if cursor clicks it then the game object is destroyed
        {

            StartCoroutine("KillBug");

        }

    }

    IEnumerator KillBug()
    {
        RuntimeManager.PlayOneShot(squishEvent, transform.position); // plays squish sound
        yield return new WaitForSeconds(0.2f);
        Destroy(this.gameObject);
        RatGameManager.ratDeathCount += 1;
    }

    void OnCollisionExit2D(Collision2D collision)
    {

        //CCC
    }
    IEnumerator ChangeAngle()
    {
        print("coroutine");
        yield return new WaitForSecondsRealtime(0.1f);
        transform.rotation = Quaternion.FromToRotation(directionSaved, direction);

    }
    
    

    

    
}