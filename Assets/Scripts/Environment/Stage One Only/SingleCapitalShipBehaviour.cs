using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SingleCapitalShipBehaviour : MonoBehaviour
{
    [SerializeField] private float shipSpeed;
    [SerializeField] private Vector3 shipDirection;

    void Update()
    {
        transform.position += shipDirection * shipSpeed * Time.deltaTime;
    }
}
