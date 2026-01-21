using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MeteoriteBehaviour : MonoBehaviour
{
    [SerializeField] private float meteoriteSpeed;
    [SerializeField] private float x;
    [SerializeField] private float y;
    [SerializeField] private float z;

    private Collider[] meteoriteColliders; 

    void Update()
    {
        transform.Rotate(x * meteoriteSpeed * Time.deltaTime, y, z);
    }
    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "Player")
        {
            meteoriteColliders = GetComponentsInChildren<SphereCollider>();
            foreach(Collider col in meteoriteColliders)
            {
                col.enabled = false;
            }
        }
    }
}
