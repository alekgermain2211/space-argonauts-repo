using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SidewayColoumn : MonoBehaviour
{
    [SerializeField] private float horizontalMoveSpeed;
    [SerializeField] private float verticalMoveSpeed;
    [SerializeField] private float spinSpeed;
    [SerializeField] private float rotateSpeed;
    [SerializeField] private float delay;
    private float timer;
    
    void Update()
    {
        transform.Rotate(Vector3.up * spinSpeed * Time.deltaTime);
        ColumnMovement();
    }

    private void ColumnMovement()
    {
        transform.Translate(Vector3.up * horizontalMoveSpeed * Time.deltaTime);
        transform.Translate(Vector3.right * verticalMoveSpeed * Time.deltaTime);
        transform.Rotate(Vector3.forward * rotateSpeed * Time.deltaTime);
        timer += Time.deltaTime;
        if (timer > delay)
        {
            horizontalMoveSpeed = -horizontalMoveSpeed;
            verticalMoveSpeed = -verticalMoveSpeed;
            timer = 0;
        }
    }
}
