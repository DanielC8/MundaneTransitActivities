using System.Collections;
using UnityEngine;
using FMODUnity;
using FMOD.Studio;

public class TargetScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public GameObject mc;

    public GameObject mcFire;

    public GameObject mcWin;
    [SerializeField] private EventReference shootEvent; // sound event
    [SerializeField] private TargetSpawnerScript tss;
    
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        
        if (collision.gameObject.CompareTag("Cursor")&& !tss.hasLost)
        {
            tss.hasWon = true;
            StartCoroutine(PlayerWin());
            SingleMicrogameManager.MicrogameSingleton.triggerMicrogameEnd(true);
            Debug.Log("Thing won");
            DuelGameManager.dgmSingleton.start.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
            DuelGameManager.dgmSingleton.start.release();
            Destroy(this.gameObject);
        }
    }
    IEnumerator PlayerWin()
    {
        RuntimeManager.PlayOneShot(shootEvent, transform.position);
        mc.SetActive(false);
        mcFire.SetActive(true);
        mcWin.SetActive(true);
        yield return new WaitForSecondsRealtime(0.01f);
        
    }
}
