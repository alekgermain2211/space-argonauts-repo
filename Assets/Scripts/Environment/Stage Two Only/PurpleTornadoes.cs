using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PurpleTornadoes : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private float delay;
    private float timer;
    void Update()
    {
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
        timer += Time.deltaTime;
        if (timer > delay)
        {
            speed = -speed;
            timer = 0;
        }
    }
}
