
using TMPro;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.UIElements;

public class BurgerScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private Rigidbody2D rb;

    public GameObject Flipper;

    public Rigidbody2D flipperRB;

    private int dir;

    private bool hit;

    private int airTime1;

    private int airTime2;

    public int points;
    public Canvas canvas;
    public TextMeshProUGUI pointsText;

    

    private bool cooked;
    void Start()
    {
        rb = this.gameObject.GetComponent<Rigidbody2D>();
        flipperRB = Flipper.GetComponent<Rigidbody2D>();
        dir = 1;
        hit = false;
        airTime1 = 0;
        airTime2 = 0;
        points = 0;
        cooked = false;
        
    }

    // Update is called once per frame
    void Update()
    {
        

    }
    void FixedUpdate()
    {
        
        if (hit == false)
        {
            
            airTime1 += 1;
            if (airTime1 == 50)
            {
                
                airTime1 = 0;
                points += 100;
            }
        }
        pointsText.text = "Points: " + points;

    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        airTime1 = 0;
        hit = true;
        Touch touch = Input.GetTouch(0);
        if (collision.gameObject.CompareTag("Cursor") && touch.phase == UnityEngine.TouchPhase.Moved)
        {
            transform.SetParent(null);
            dir *= -1;
            rb.linearVelocityY = 10;
            rb.AddTorque(10 * dir);
            transform.Rotate (120,120,0);

        }
        else if (collision.gameObject.CompareTag("Cursor") && touch.phase == UnityEngine.TouchPhase.Ended)
        {
            transform.SetParent(collision.transform);
        }
        else if (collision.gameObject.CompareTag("Target") && points >= 300)
        {
            cooked = true;
            SingleMicrogameManager.MicrogameSingleton.triggerMicrogameEnd(true);
            print("win");
        }
    
    }
    void OnCollisionExit2D(Collision2D collision)
    {
        
        hit = false;
        

    }

}//
