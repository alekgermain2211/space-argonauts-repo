using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClosingWall : MonoBehaviour
{
    [SerializeField] private GameObject topWall;
    [SerializeField] private GameObject bottomWall;
    [SerializeField] private float speed;
    [SerializeField] private float delay;
    private float timer;

    void Update()
    {
        OpenAndCloseWalls();
    }
    private void OpenAndCloseWalls()
    {
        topWall.transform.Translate(Vector3.forward * -1 * speed * Time.deltaTime);
        bottomWall.transform.Translate(Vector3.forward * speed * Time.deltaTime);
        timer += Time.deltaTime;
        if(timer > delay)
        {
            speed = -speed;
            timer = 0;    
        }
    }
}
