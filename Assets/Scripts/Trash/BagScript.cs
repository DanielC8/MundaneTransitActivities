using UnityEngine;

public class BagScript : MonoBehaviour
{
    public RatGameManager RGM;

    public Sprite[] bagSprites;
    public SpriteRenderer sr;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        sr.sprite = bagSprites[RGM.ratDeathCount-1];
    }
}
