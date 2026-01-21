using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CapitalShipsBehaviour : MonoBehaviour
{
    [SerializeField] private float shipSpeed; 
    void Update()
    {
        transform.position += Vector3.right * shipSpeed * Time.deltaTime;
    }
}
