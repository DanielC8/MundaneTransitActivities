using UnityEngine;

public class LeverController : MonoBehaviour
{

    public GameObject knob;

    public Sprite sprite1;
    public Sprite sprite2;
    public Sprite sprite3;

    private SpriteRenderer sr;




    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        float yValue = knob.transform.position.y;
        if (yValue > 1.55f)
        {
            //sprite 1
            sr.sprite = sprite1;

        }
        else if (yValue > -2.3f)
        {
            //sprite 2;
            sr.sprite = sprite2;
        }
        else
        {
            //sprite 3;
            sr.sprite = sprite3;
        }
    }
}
