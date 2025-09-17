using System.Collections;
using System.ComponentModel.Design;
using FMODUnity;
using FMOD.Studio;
using UnityEngine;

public class VendingItems : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject vendingMachineGameManager;

    public VendingMachineGameManager VendingMachineGameManager;

    private Rigidbody2D rb;

    private bool active;
    [SerializeField] private EventReference tumbleEvent;
    

    void Awake()
    {
        rb = this.gameObject.GetComponent<Rigidbody2D>();
        active = false;
    }

    void Start()
    {
        VendingMachineGameManager = vendingMachineGameManager.GetComponent<VendingMachineGameManager>();

        rb.bodyType = RigidbodyType2D.Static;
        tumbleEvent = RuntimeManager.PathToEventReference("event:/tumble");
    }

    // Update is called once per frame
    void Update()
    {
        if (VendingMachineGameManager.win == true && active == false)
        {
            active = true;
            StartCoroutine(tubmbleItem());
        }
    }
    IEnumerator tubmbleItem()
    {
        yield return new WaitForSeconds(0.25f);
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.AddTorque(100);
        RuntimeManager.PlayOneShot(tumbleEvent, transform.position);
    }
}
//