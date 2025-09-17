using UnityEngine;

public class JoystickTest : MonoBehaviour
{

    private RectTransform canvasRectTransform;

    private RectTransform joystickRectTransform;

    public float joystickRadius;

    public float interactRadius;

    public Vector2 normalizedDirection;

    public Vector2 anchoredPoint;




    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        canvasRectTransform = GameObject.Find("JoyStickCanvas").GetComponent<RectTransform>();
        joystickRectTransform = GetComponent<RectTransform>();
        normalizedDirection = Vector2.zero;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.touchCount > 0  && SingleMicrogameManager.isGameplayActive)
        {

            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Stationary || touch.phase == TouchPhase.Moved)
            {
                Vector2 localPoint;
                if (RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRectTransform, touch.position, null, out localPoint))
                {
                    Vector2 updatedPoint = localPoint - anchoredPoint;
                    if (updatedPoint.magnitude < interactRadius)
                    {
                        if (updatedPoint.magnitude > joystickRadius)
                        {
                            updatedPoint = updatedPoint.normalized * joystickRadius;
                        }
                        normalizedDirection = updatedPoint/joystickRadius;
                        joystickRectTransform.anchoredPosition = updatedPoint;
                    }
                    else
                    {
                        normalizedDirection = Vector2.zero;
                        joystickRectTransform.anchoredPosition = Vector2.zero;
                    }
                    
                }
            }
            else
            {
                normalizedDirection = Vector2.zero;
                joystickRectTransform.anchoredPosition = Vector2.zero;
            }
        }
        
    }

    public float GetAxis(string axis)
    {
        if (axis == "Horizontal")
        {
            //     if (normalizedDirection.x > 0)
            //     {
            //         return 1;
            //     }
            //     else if (normalizedDirection.x < 0)
            //     {
            //         return -1;
            //     }
            return normalizedDirection.x;
        }
        else if (axis == "Vertical")
        {
            // if (normalizedDirection.y > 0)
            // {
            //     return 1;
            // }
            // else if (normalizedDirection.y < 0)
            // {
            //     return -1;
            // }
            return normalizedDirection.y;
        }
        return 0;
    }

}
