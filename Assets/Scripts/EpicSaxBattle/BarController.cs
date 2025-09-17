using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class BarController : MonoBehaviour
{

    public SpriteRenderer bar;
    public Color ogColor;

    public Color redColor;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void UpdateScore(float score)
    {
        bar.color = Color.Lerp(redColor, ogColor, score/100);
        transform.position = new Vector3(score / 100 * 5.25f - 5.25f, transform.position.y, transform.position.z);
        transform.localScale = new Vector3(score / 50 * 5.25f , 0.425f, 1);
    }
}
