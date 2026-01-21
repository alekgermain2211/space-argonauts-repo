using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StageTwoGolem : MonoBehaviour
{
    [SerializeField] private float golemSpeed;
    void Update()
    {
        transform.Translate(Vector3.forward * golemSpeed * Time.deltaTime);
    }
}
