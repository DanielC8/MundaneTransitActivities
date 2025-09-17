using System.Collections;
using UnityEngine;
using FMODUnity;
using FMOD.Studio;

public class BeatController : MonoBehaviour
{
    public SpriteRenderer beatBorder;
    public Color originalColor;
    public Color fadedColor;

    public Vector3 startScale;
    public Vector3 endScale;

    private Vector3 startCords;
    private Vector3 endCords;

    public float endYVal;

    public bool isEnemy;

    private float bias;

    public bool missed;
    public float lifetime;

    public GameObject coloredParticles;

    public bool isPlayer;
    public GameObject playerPlay;
    private Animator playerAnimator;

    [SerializeField] private EventReference noteEvent;
    private EventInstance start; // sound
    public static BeatController bcSingleton;

    private int lineIndex;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        if (isPlayer)
        {
            playerPlay = GameObject.Find("PlayerPlaying");
        }
    }
    void Start()
    {
        if (isPlayer)
        {
            playerAnimator = playerPlay.GetComponent<Animator>();
        }

        startCords = transform.position;
        endCords = new Vector3(startCords.x, endYVal, startCords.z);
        noteEvent = RuntimeManager.PathToEventReference("event:/jazzNotes");
        start = RuntimeManager.CreateInstance(noteEvent);

        StartCoroutine(ScaleEverything());

        bias = Vector3.Distance(startScale.normalized, endScale.normalized);

        //Start at larger scale.
        beatBorder.transform.localScale = startScale;

        lineIndex = (int)((transform.position.x + 3.3f) / 2.2f) + 1;
        if (transform.position.x == -3.3f)
        {
            lineIndex = 0;
        }
        Debug.Log(lineIndex + "," + transform.position.x);
    }

    public IEnumerator ScaleEverything()
    {
        for (float i = 0; i < lifetime; i += Time.deltaTime)
        {
            beatBorder.transform.localScale = Vector3.Lerp(startScale, endScale, i / lifetime);
            beatBorder.color = Color.Lerp(fadedColor, originalColor, i / 1.5f);
            transform.position = Vector3.Lerp(startCords, endCords, i / lifetime);
            yield return null;
        }
    }

    public void OnMouseDown()
    {
        if (!isEnemy)
        {
            float score;
            // early is 0 100 is on time
            try
            {
                score = bias - (Vector3.Distance(beatBorder.transform.localScale.normalized, (new Vector3(1.15f, 1.15f, 1)).normalized));
            }
            finally
            {
                score = bias - (Vector3.Distance((new Vector3(1.15f, 1.15f, 1)).normalized, beatBorder.transform.localScale.normalized));
            }
            score *= 100 / bias;
            transform.parent.gameObject.GetComponent<BeatSpawner>().life -= (100 - score) / 2;
            Debug.Log("Score: " + score);
            missed = false;
            Destroy(gameObject, 0.001f);
        }

    }

    void OnDestroy()
    {
        if (isPlayer && !missed)
        {
            start.setParameterByName("note", lineIndex);
            Debug.Log("line index inside OnDestroy(): " + lineIndex);
            RuntimeManager.PlayOneShot(noteEvent, transform.position);
            playerAnimator.SetTrigger("playNote");   
        }
        
        Destroy(Instantiate(coloredParticles, transform.position, transform.rotation), 5f);
        if (missed)
        {
            playerAnimator.SetTrigger("missNote");   
            Debug.Log("errerr");
            transform.parent.gameObject.GetComponent<BeatSpawner>().life -= 20;
        }
    }
}