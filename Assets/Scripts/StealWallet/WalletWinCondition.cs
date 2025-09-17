using UnityEngine;
using FMODUnity;
using FMOD.Studio;

public class WalletWinCondition : MonoBehaviour
{

    [SerializeField] private EventReference moneySound;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        moneySound = RuntimeManager.PathToEventReference("event:/win");
    }

    // Update is called once per frame
    void Update()
    {

    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        RuntimeManager.PlayOneShot(moneySound, transform.position);
        if (collision.gameObject.CompareTag("Target"))
        {
            SingleMicrogameManager.MicrogameSingleton.triggerMicrogameEnd(true);
        }
    }
}
