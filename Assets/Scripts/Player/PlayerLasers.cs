using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerLasers : MonoBehaviour
{
    [SerializeField] Vector3 scale;
    private void Update()
    {
        scale.x = transform.localScale.x;
        scale.y = transform.localScale.y;
        scale.z = transform.localScale.z;   
    }
}