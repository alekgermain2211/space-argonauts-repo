using Cinemachine.Examples;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossMeteorRain : MonoBehaviour
{
    [SerializeField] private float rotateSpeed;
    [SerializeField] private float forwardSpeed;
    [SerializeField] private float rightSpeed;
    [SerializeField] private GameObject meteorRain1;
    [SerializeField] private GameObject meteorRain2;
    [SerializeField] private GameObject meteorRain3;
    [SerializeField] private GameObject meteorRain4;

    void Update()
    {
        StartCoroutine(MeteorRainRotation());
    }

    private IEnumerator MeteorRainRotation()
    {
        transform.Rotate(new Vector3(0, rotateSpeed * Time.deltaTime, 0));
        yield return new WaitForSeconds(6f);
        rotateSpeed = 0;
        StartCoroutine(MeteorRainOutwardMotion());
    }
    private IEnumerator MeteorRainOutwardMotion()
    {
        meteorRain1.transform.Translate(new Vector3 (0, 0, forwardSpeed * Time.deltaTime));
        meteorRain2.transform.Translate(new Vector3(0, 0, -forwardSpeed * Time.deltaTime));
        meteorRain3.transform.Translate(new Vector3(rightSpeed * Time.deltaTime, 0, 0));
        meteorRain4.transform.Translate(new Vector3(-rightSpeed * Time.deltaTime, 0, 0));
        yield return new WaitForSeconds(1f);
        forwardSpeed += 50;
        rightSpeed += 50;
    }
}
