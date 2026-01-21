using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

public class Crosshair : MonoBehaviour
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
}
