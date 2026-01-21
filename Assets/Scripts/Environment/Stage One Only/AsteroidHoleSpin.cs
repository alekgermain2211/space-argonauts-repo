using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AsteroidHoleSpin : MonoBehaviour
{
    [SerializeField] private float spinSpeed;
    [SerializeField] private float x;
    [SerializeField] private float y;
    [SerializeField] private float z;
    void Update()
    {
        transform.Rotate(x, y, z * spinSpeed * Time.deltaTime, Space.Self);
    }
}
