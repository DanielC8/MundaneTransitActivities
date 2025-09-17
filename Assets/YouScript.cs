using UnityEngine;

public class YouScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private int counter;
    void Start()
    {
        counter = 0;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        counter += 1;
        if (counter == 125)
        {
            Destroy(this.gameObject);
        }
    }
}
