using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossStageRocks : MonoBehaviour
{
    [SerializeField] private float torque;
    private Rigidbody body;
    void Start()
    {
         body = GetComponent<Rigidbody>();  
    }

    void Update()
    {
        body.AddTorque(new Vector3(0, torque, 0), ForceMode.Impulse);
    }
}
