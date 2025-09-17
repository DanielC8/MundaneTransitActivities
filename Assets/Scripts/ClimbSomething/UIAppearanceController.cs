using UnityEngine;

public class UIAppearanceController : MonoBehaviour
{
    public GameObject controllerCanvas;
    public GameObject joystickCanvas;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("e");
    }

    // Update is called once per frame
    void Update()
    {
        if (SingleMicrogameManager.isGameplayActive && !controllerCanvas.activeSelf)
        {
            controllerCanvas.SetActive(true);
            joystickCanvas.SetActive(true);
        }
    }
}
