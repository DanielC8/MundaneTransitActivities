using System.Collections;
using System.ComponentModel;
using Unity.VisualScripting;
using UnityEngine;
using FMODUnity;
using FMOD.Studio;

public class TrashScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject bug;

    private Vector2 direction;

    private Vector2 directionSaved;

    private Touch touch;

    private float xCord;

    private float yCord;

    public GameObject ratGameManager;

    public RatGameManager RatGameManager;

    public Sprite[] spriteOptions;

    //sound events
    [SerializeField] private EventReference squishEvent;

    void Awake()
    {
        xCord = Random.Range(-8f, 7.5f);
        yCord = Random.Range(-3f, 3f);
        direction = new Vector2(1, 1);
        GetComponent<SpriteRenderer>().sprite = spriteOptions[Random.Range(0, spriteOptions.Length)];    

    }

    void Start()
    {
        
        transform.position = new Vector3(xCord, yCord, transform.position.z);
        RatGameManager = ratGameManager.GetComponent<RatGameManager>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
         if (collision.gameObject.CompareTag("Cursor")) //if cursor clicks it then the game object is destroyed
        {

            StartCoroutine("KillBug");

        }

    }

    IEnumerator KillBug()
    {
         // plays sound
        yield return new WaitForSeconds(0.2f);
        Destroy(this.gameObject);
        RatGameManager.ratDeathCount += 1;
    }

    void OnCollisionExit2D(Collision2D collision)
    {

        //CCC
    }

    
    

    

    
}