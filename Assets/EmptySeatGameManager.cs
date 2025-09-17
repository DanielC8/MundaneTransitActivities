using UnityEngine;

public class EmptySeatGameManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Camera Camera;

    void Start()
    {
        Camera.orthographic = true;
        Camera.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
