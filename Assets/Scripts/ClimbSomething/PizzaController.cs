using UnityEngine;

public class PizzaController : MonoBehaviour
{
    private bool collidedBefore;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        collidedBefore = false;
    }

    // Update is called once per frame
    void Update()
    {

    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && !collidedBefore)
        {
            //PIZZA GOT
            collidedBefore = true;
            SingleMicrogameManager.MicrogameSingleton.triggerMicrogameEnd(true);
            Destroy(gameObject, 0.1f);
        }
    }
}
