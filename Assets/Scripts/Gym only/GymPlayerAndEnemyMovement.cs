using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class GymPlayerAndEnemyMovement : MonoBehaviour
{
    [SerializeField] private float speed = 20;
    void Update()
    {
        transform.Translate(Vector3.forward * speed * Time.deltaTime); 
    }
}
