using UnityEngine;

public class FloorScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject ratCatcher;

    public RatCatcherScript RatCatcherScript;
    void Start()
    {
        RatCatcherScript = ratCatcher.GetComponent<RatCatcherScript>();
    }

    // Update is called once per frame
    void Update()
    {
        if (SingleMicrogameManager.isGameplayActive == true && RatCatcherScript.timer < 21 )
        {
            transform.Translate(new Vector2(-6, 0) * Time.deltaTime);
        }
    }
}
