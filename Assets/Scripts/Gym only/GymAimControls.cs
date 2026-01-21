using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GymAimControls : MonoBehaviour
{
    [SerializeField] private float speed;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        float mouseHorizontalInput = Input.GetAxis("Mouse X");
        float mouseVerticalInput = Input.GetAxis("Mouse Y");

        CrosshairMovement(mouseHorizontalInput, mouseVerticalInput, speed);
    }
    void CrosshairMovement(float Xaxis, float Yaxis, float shipSpeed)
    {
        transform.localPosition += (new Vector3(Xaxis, Yaxis, 0) * shipSpeed * Time.deltaTime);
    }
    void ClampPosition()
    {
        if (transform.localPosition.x <= -240)
        {
            transform.localPosition = new Vector3(-240, transform.localPosition.y, transform.localPosition.z);
        }
        if (transform.localPosition.x >= 240)
        {
            transform.localPosition = new Vector3(240, transform.localPosition.y, transform.localPosition.z);
        }
        if (transform.localPosition.y <= -130)
        {
            transform.localPosition = new Vector3(transform.localPosition.x, -130, transform.localPosition.z);
        }
        if (transform.localPosition.y >= 130)
        {
            transform.localPosition = new Vector3(transform.localPosition.x, 130, transform.localPosition.z);
        }
    }
}
