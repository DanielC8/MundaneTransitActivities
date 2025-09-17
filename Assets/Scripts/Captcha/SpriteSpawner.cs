using UnityEngine;

public class SpriteSpawner : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public GameObject bug;

    public GameObject card;

    public GameObject dog;

    public GameObject guitar;

    public GameObject train;

    public int questionPicker;

    void Start()
    {
        questionPicker = Random.Range(1, 6);
        Choose();
    }

    // Update is called once per frame
    void Update()
    {
       
    }
    void Choose()
    {
        if (questionPicker == 1)
        {
            Instantiate(bug, transform.position, transform.rotation, SingleMicrogameManager.MicrogameSingleton.transform);
        }
        else if (questionPicker == 2)
        {
            Instantiate(card, transform.position, transform.rotation, SingleMicrogameManager.MicrogameSingleton.transform);
        }
        else if (questionPicker == 3)
        {
            Instantiate(dog, transform.position, transform.rotation, SingleMicrogameManager.MicrogameSingleton.transform);
        }
        else if (questionPicker == 4)
        {
            Instantiate(guitar, transform.position, transform.rotation, SingleMicrogameManager.MicrogameSingleton.transform);
        }
        else if (questionPicker == 5)
        {
            Instantiate(train, transform.position, transform.rotation, SingleMicrogameManager.MicrogameSingleton.transform);
        }
    }
}
