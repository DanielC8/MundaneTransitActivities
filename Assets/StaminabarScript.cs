using UnityEngine;

public class StaminabarScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject RatCatcher;

    public RatCatcherScript RatCatcherScript;

    private float scaleFactor;
    void Start()
    {
        scaleFactor = 1f;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void FixedUpdate()
    {
        //scaleFactor -= 1f;
        //transform.localScale = new Vector3(scaleFactor, 2.0f, 2.0f);
    }
}
