using UnityEngine;

public class ButtonCardReaderScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject VendingGameManager;

    public VendingMachineGameManager VendingMachineGameManager;

    public Renderer renderer;
    

    void Start()
    {
        VendingMachineGameManager = VendingGameManager.GetComponent<VendingMachineGameManager>();
        renderer = this.gameObject.GetComponent<Renderer>();
        //renderer.material.color = new Color(0, 255, 0, 20);
        
    }

    // Update is called once per frame
    void Update()
    {

    }
   
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Cursor"))
        {
            VendingMachineGameManager.buttonPressed = true;
            

           
            //renderer.material.color = new Color(255,255,255,20);
        }
    }
}
