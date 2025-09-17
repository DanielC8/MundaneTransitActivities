using System.Data;
using UnityEngine;

public class ActualRatScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private bool touched;
    public GameObject ratCatcher;

    public RatCatcherScript RatCatcherScript;

    public Rigidbody2D rb;

    public GameObject floor;

    public GameObject dudeAnimatior;

    public Animator dudeAnimation;

    void Start()
    {
        touched = false;
        RatCatcherScript = ratCatcher.GetComponent<RatCatcherScript>();
        dudeAnimation = dudeAnimatior.GetComponent<Animator>();
        
    }

    // Update is called once per frame
    void Update()
    {

        if (touched == false && SingleMicrogameManager.isGameplayActive == true)
        {
            print("should be moving");
            rb.linearVelocity = new Vector2(0, -2);
        }
        if (RatCatcherScript.stamina == 0)
        {
            floor.transform.parent = null;
            rb.linearVelocity = new Vector2(0, 10);
            //dudeAnimatior.StopPlayback();
        }

    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        rb.linearVelocity = new Vector2(0, 0);
        
        touched = true;
        print("rat has been touched");
        
        if (collision.gameObject.CompareTag("Player"))
        {

            SingleMicrogameManager.MicrogameSingleton.triggerMicrogameEnd(true);
            Destroy(this);
        }
    }

}
//