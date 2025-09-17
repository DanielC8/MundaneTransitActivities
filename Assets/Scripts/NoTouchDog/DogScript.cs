using UnityEngine;

public class DogScript : MonoBehaviour
{
    [SerializeField] private Animator anim;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        
        if (collision.gameObject.CompareTag("Cursor"))
        {
            anim.SetTrigger("DogPet");
            SingleMicrogameManager.MicrogameSingleton.triggerMicrogameEnd(false);
            Debug.Log("Thing lost");
        }
    }
}
