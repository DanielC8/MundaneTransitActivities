using TMPro;
using UnityEngine;

public class oneToOneGyroControlObject : MonoBehaviour
{

    private Vector3 smthGyroMoveDir;
    //public TextMeshProUGUI textthing;
    [SerializeField] private Rigidbody2D rb;

    private static Quaternion GyroToUnity(Quaternion q)
    {
        return new Quaternion(q.x, q.y, -q.z, -q.w);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Input.gyro.enabled = true;
        //initialGyroAttitude = GyroToUnity(Input.gyro.attitude);

    }

    // Update is called once per frame
    void Update()
    {
        Debug.Log(GyroToUnity(Input.gyro.attitude).eulerAngles);
        //textthing.text = GyroToUnity(Input.gyro.attitude).eulerAngles.ToString();
        smthGyroMoveDir = Input.gyro.rotationRate;
        smthGyroMoveDir.z = 0;
        float y = smthGyroMoveDir.x;
        smthGyroMoveDir.x = -smthGyroMoveDir.y;
        smthGyroMoveDir.y = y;
        rb.linearVelocity = smthGyroMoveDir * 10;
        //help

    }
    void OnDestroy()
    {
        Input.gyro.enabled = false;
    }

}
