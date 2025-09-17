using UnityEngine;

public class destroyOnContact : MonoBehaviour
{
    [SerializeField] private RatGameManager rgm;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        Destroy(collision.gameObject);
        if (rgm)
        {
            rgm.ratDeathCount++;
        }
    }
}
