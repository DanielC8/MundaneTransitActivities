using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadActualStartScene : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Invoke("loadScene1", 3);
    }

    // Update is called once per frame
    void Update()
    {

    }
    public void loadScene1()
    {
        SceneManager.LoadScene(1);
    }
}
