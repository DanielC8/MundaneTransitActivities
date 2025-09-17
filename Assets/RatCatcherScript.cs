using System;
using TMPro;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Animations;


public class RatCatcherScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float speed;
    public bool tapTrue;

    public int timer;

    private bool hit;

    public Canvas UI;

    public TextMeshProUGUI staminaText;

    //public TextMeshProUGUI multiplierText;

    public SingleMicrogameManager SingleMicrogameManager;

    public  int stamina;

    //public float multiplier;

    private bool multiOn;

    private Rigidbody2D rb;

    public GameObject rangeFinder;


    void Start()
    {
        speed = 1.3f;
        tapTrue = false;
        timer = 0;
        hit = false;

        stamina = 100;
        // staminaText.text = "Stamina: ";
        //multiplierText.text = "Speed Multiplier: ";
        //multiplier = 0f;
        multiOn = true;
        rb = this.gameObject.GetComponent<Rigidbody2D>();
        
        


    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (SingleMicrogameManager.isGameplayActive == true)
        {
            
            if (multiOn)
            {
                //multiplier += 0.02f;
            }
            if (stamina > 0)
            {
                transform.Translate(new Vector2(0, 1) * Time.deltaTime);
                stamina -= 1;
            }


            if (Input.touchCount > 0)
            {
                tapTrue = true;
                rangeFinder.gameObject.transform.SetParent(null);

            }

            if (hit == false && timer == 50)
            {
                SingleMicrogameManager.MicrogameSingleton.triggerMicrogameEnd(false);
            }
            if (stamina == 0)
            {
                SingleMicrogameManager.MicrogameSingleton.triggerMicrogameEnd(false);
                Destroy(rangeFinder);
            }
            //staminaText.text = "Stamina: " + stamina.ToString();
            //multiplierText.text = "Speed Multiplier: " + multiplier.ToString("F2");
            if (tapTrue && timer <= 24)
            {
                timer += 1;


                //timer += 1;
                transform.Translate(new Vector2(0, 1) * Time.deltaTime * speed);
                if (timer <= 10)
                {
                    speed += 0.05f;
                }
                else if (timer > 10 && timer <= 20)
                {
                    speed -= 0.04f;
                    multiOn = false;
                }

            }
            if (stamina == 0)
            {
                Destroy(this);
            }
        }
    }
    void Update()
    {
        
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        hit = true;
        rb.linearVelocity = new Vector2(0, 0);
        if (collision.gameObject.CompareTag("Target"))
        {
            Destroy(rangeFinder);
            Destroy(this);
        }
    }
}
