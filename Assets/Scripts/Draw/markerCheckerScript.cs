using UnityEngine;

public class markerCheckerScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject gameManager;

    public DrawGameManager DrawGameManager;

    private bool overlap;
    void Start()
    {
        DrawGameManager = gameManager.GetComponent<DrawGameManager>();
        overlap = false;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        print("a collisoon hapened");
        if (collision.gameObject.CompareTag("Target") && overlap == false)
        {
            DrawGameManager.triggerCounter += 1;
            overlap = true;
        }
    }
    

}
