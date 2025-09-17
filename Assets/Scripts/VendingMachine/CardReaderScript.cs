using UnityEngine;
using FMODUnity;
using FMOD.Studio;

public class CardReaderScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject VendingGameManager;

    public VendingMachineGameManager VendingMachineGameManager;

    public Renderer renderer;
    public SpriteRenderer litUpButtons;

    public GameObject card;

    public GameObject arrow;

    public CardDraggableItemPhysicsBased CardDraggableItemPhysicsBased;
    [SerializeField] private EventReference cardSwipe; // sound event
    void Start()
    {
        VendingMachineGameManager = VendingGameManager.GetComponent<VendingMachineGameManager>();
        renderer = this.gameObject.GetComponent<Renderer>();
        renderer.material.color = Color.red;
        CardDraggableItemPhysicsBased = card.GetComponent<CardDraggableItemPhysicsBased>();
    }

    // Update is called once per frame
    void Update()
    {

    }
   
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("GameController"))
        {
            VendingMachineGameManager.cardSwiped = true;
            RuntimeManager.PlayOneShot(cardSwipe, transform.position);

            renderer.material.color = Color.green;
            CardDraggableItemPhysicsBased.used = true;
            litUpButtons.enabled = true;
            arrow.SetActive(true);
        }
    }
}
