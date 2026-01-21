using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MeteorRain : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private float delay;
    private BoxCollider meteorCollider;
    private float timer;
    void Start()
    {
        meteorCollider = GetComponent<BoxCollider>();
    }

    void Update()
    {
        transform.Translate(Vector3.right * speed * Time.deltaTime);
        timer += Time.deltaTime;
        if (timer > delay)
        {
            speed = -speed;
            timer = 0;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            meteorCollider.enabled = false;
        }
    }
}
