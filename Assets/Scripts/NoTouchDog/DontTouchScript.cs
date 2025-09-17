using UnityEngine;

public class DontTouchScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private int counter1;

    public int killTimer;

    private int duelNumber;

    public GameObject target, targetInstance;

    //private GameObject[] targets;

    public int win;
    void Start()
    {
        counter1 = 0;
        duelNumber = Random.Range(250, 501);
        killTimer = 0;
        targetInstance = Instantiate(target, new Vector3(0, 1, 0), transform.rotation, SingleMicrogameManager.MicrogameSingleton.transform);
    }

    // Update is called once per frame
    void Update()
    {

    }

    void FixedUpdate()
    {
        // killTimer += 1;
        // if (killTimer == 375)
        // {
        //     targets = GameObject.FindGameObjectsWithTag("Target");
        //     foreach (GameObject targetObject in targets)
        //     {
        //         Destroy(targetObject);


        //     }



        // }
        
    }
    
}
