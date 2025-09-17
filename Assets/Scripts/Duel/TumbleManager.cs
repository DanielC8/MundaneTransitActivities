using System.Collections;
using UnityEngine;

public class TumbleManager : MonoBehaviour
{
    public GameObject tumbleweed;
    private bool tumbleActive;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        tumbleActive = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (SingleMicrogameManager.isGameplayActive && !tumbleActive)
        {
            tumbleActive = true;
            StartCoroutine(tumbleCoroutine());
        }

    }
    IEnumerator tumbleCoroutine()
    {
        yield return new WaitForSeconds(0.5f);
        tumbleweed.SetActive(true);
    }
}
