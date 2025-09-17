using UnityEngine;

public class DrawGameManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public int triggerCounter;

    private bool win;
    void Start()
    {
        triggerCounter = 0;
    }

    // Update is called once per frame
    void Update()
    {
        if (triggerCounter > 20 && win == false)
        {
            SingleMicrogameManager.MicrogameSingleton.triggerMicrogameEnd(true);
            win = true;
        }
    }
}
