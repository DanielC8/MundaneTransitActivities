using UnityEngine;

public class Drag : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.touchCount > 0 && SingleMicrogameManager.isGameplayActive)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Stationary || touch.phase == TouchPhase.Moved)
            {
                Vector3 touchPos = Camera.main.ScreenToWorldPoint(new Vector3(touch.position.x, touch.position.y, 10));
                if (touchPos.y < -0.49f)
                {
                    touchPos.y = -0.49f;
                }
                transform.position = touchPos;
            }
        }
    }

}
