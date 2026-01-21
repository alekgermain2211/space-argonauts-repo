using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IntroObjectsToRotate : MonoBehaviour
{
    [SerializeField] private float rotation;
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        transform.transform.transform.Rotate(0, 1 * rotation * Time.deltaTime, 0);
    }
}
