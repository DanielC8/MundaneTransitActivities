using UnityEngine;

public class LinearMoveInDirection : MonoBehaviour
{
    public float speed;
    public Vector3 direction;
    public bool doIMoveYet;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (doIMoveYet && SingleMicrogameManager.isGameplayActive) {
            this.transform.Translate(direction*speed*Time.deltaTime);
        }
    }
}
