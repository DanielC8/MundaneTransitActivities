using UnityEngine;

public class ItemScript : MonoBehaviour
{
    private Animator animator;
    private float times;

    public bool isWin;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        times = 0;
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        times += Time.deltaTime;
        if (times > 5 / 3 && !isWin)
        {
            Debug.Log(isWin);
            Destroy(gameObject);
        }
        if (isWin && transform.position.y < 0f)
        {
            GetComponent<Rigidbody2D>().linearVelocityY = 0;
            transform.position = new Vector3(transform.position.x, 0f, transform.position.z);
        }
    }
}
