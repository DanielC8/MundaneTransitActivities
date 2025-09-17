using UnityEngine;

public class TestMicrogame : MonoBehaviour
{
    private SingleMicrogameManager smm;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        smm = SingleMicrogameManager.MicrogameSingleton; //this might be a race condition waiting to happen....
        Debug.Log(smm);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            smm.triggerMicrogameEnd(true);
        }
    }
}
