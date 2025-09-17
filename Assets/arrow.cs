using System.Threading;
using UnityEngine;

public class arrow : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public GameObject VendingGameManager;

    public VendingMachineGameManager VendingMachineGameManager;

    private int dir;

    private bool start;

    void Start()
    {
        this.gameObject.SetActive(false);
        VendingMachineGameManager = VendingGameManager.GetComponent<VendingMachineGameManager>();
        dir = 1;
        start = true;
        
    
    }

    // Update is called once per frame
    void Update()
    {
        if (start == true)
        {
            transform.Translate(new Vector2(0,1) * Time.deltaTime );
        }


    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        print("There ha been a collision");
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            start = false;
            dir = -dir;
            transform.Translate(new Vector2(0, dir) * Time.deltaTime);
        }
    }

}
