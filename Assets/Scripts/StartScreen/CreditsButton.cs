using UnityEngine;

public class CreditsButton : MonoBehaviour
{
    [SerializeField] private Animator anim;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
    public void showCredits()
    {
        anim.SetBool("isCredits", !anim.GetBool("isCredits"));
    }
}
