using NUnit.Framework.Constraints;
using UnityEngine;

public class ItemGenerator : MonoBehaviour
{
    public GameObject[] items;

    public GameObject[] winningItems;
    private GameObject newItem;

    public int randomIndex;

    public bool pulled;
    public bool done;

    private bool areYouFinished;

    private float duration;

    public GameObject prev;
    private ItemGenerator prevS;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pulled = false;
        done = false;
        areYouFinished = false;
        if (prev != null)
        {
            prevS = prev.GetComponent<ItemGenerator>();   
        }
    
    }

    // Update is called once per frame
    void Update()
    {
        if (pulled && !done && (newItem == null || newItem.GetComponent<Transform>().position.y < -0.78f))
        {
            randomIndex = Random.Range(0, 3);
            newItem = Instantiate(items[randomIndex], transform.position + new Vector3(0, 1.27f, 0), transform.rotation, gameObject.transform);
            newItem.GetComponent<Rigidbody2D>().linearVelocityY = -10;
            //newItem.GetComponent<Animator>().speed = GetSpeed();
        }
        // else if (!pulled && done)
        // {
        //     done = false;
        //     randomIndex = Random.Range(0, 3);
        //     newItem = Instantiate(items[randomIndex]);
        //     newItem.GetComponent<Animator>().SetTrigger("Win");
        //     //newItem.GetComponent<Animator>().speed = GetSpeed();
        // }

        else if (done && !areYouFinished)
        {
            Debug.Log("h");
            done = false;
            pulled = false;
            areYouFinished = true;
            randomIndex = Random.Range(0, 3);
            while (prev != null && randomIndex == prev.GetComponent<ItemGenerator>().randomIndex)
            {
                randomIndex = Random.Range(0, 3);
            }
            GameObject finalItem = Instantiate(items[randomIndex], transform.position + new Vector3(0, 2.27f, 0), transform.rotation, gameObject.transform);
            finalItem.GetComponent<ItemScript>().isWin = true;
            finalItem.GetComponent<Rigidbody2D>().linearVelocityY = -10;
           
            
            //newItem.GetComponent<Animator>().speed = GetSpeed();
        }
        
        // if (Time.time > duration)
        // {
        //     StopLever();
        // }

    }   

    public void PullLever(float timeSpin)
    {
        //duration = timeSpin;
        pulled = true;
    }

    public void StopLever()
    {
        pulled = false;
        done = true;
    }

    // private float GetSpeed()
    // {
    //     float timediff = Time.time;
    //     if (timediff < 1) {
    //         return timediff * 2;
    //     }
    //     else if (timediff < duration - 1)
    //     {
    //         return 2;
    //     }
    //     else {
    //         return 2 - (timediff + 1-duration) * 1 ;
    //     } 
    // }
}
