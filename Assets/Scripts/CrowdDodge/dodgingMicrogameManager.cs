using UnityEngine;

public class dodgingMicrogameManager : MonoBehaviour //terrible name. oops
{
    [SerializeField] private DraggableItemPhysicsBased dragPlayer;
    [SerializeField] private LinearMoveInDirection playerLinearMoveOnFail;
    [SerializeField] private Rigidbody2D rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (SingleMicrogameManager.isGameplayActive && collision.gameObject.CompareTag("Obstacle"))
        {
            dragPlayer.enabled = false;
            rb.simulated = false;
            playerLinearMoveOnFail.doIMoveYet = true;
            SingleMicrogameManager.MicrogameSingleton.triggerMicrogameEnd(false);
            //FMOD TODO sfx 
            //todo vfx  like wobbly screen or smth
        }
    }
}
