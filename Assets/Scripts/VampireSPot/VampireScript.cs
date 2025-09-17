using UnityEngine;

public class VampireScript : MonoBehaviour
{

    public Sprite vampireSprite;

    public bool vampire;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (vampire)
        {
            GetComponent<SpriteRenderer>().sprite = vampireSprite;
        }
    }

    // Update is called once per frame
    void Update()
    {

    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && vampire)
        {
            Destroy(this);
        }
    }
}
