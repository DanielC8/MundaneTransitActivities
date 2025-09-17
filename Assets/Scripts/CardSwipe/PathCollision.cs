using UnityEngine;
using FMODUnity;
using FMOD.Studio;

public class PathCollision : MonoBehaviour
{
    public CardScript.Path path;

    public CardScript playerScript;

    // Sound events
    [SerializeField] private EventReference cardSwipe;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerScript = GameObject.Find("Square-Card").GetComponent<CardScript>(); 
    }

    // Update is called once per frame
    void Update()
    {

    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        GameObject player = collision.gameObject;
        if (playerScript.pathState == path - 1) {
            playerScript.pathState = path;
            
        }
        // Checks which collider is used and calls cardSwipe sound 
        if (playerScript.pathState == CardScript.Path.path2)
        {
            // Plays cardswipe
            RuntimeManager.PlayOneShot(cardSwipe, transform.position);
        }
        
    }
}
