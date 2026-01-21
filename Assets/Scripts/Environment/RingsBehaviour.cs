using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RingsBehaviour : MonoBehaviour
{
    [SerializeField] EventManager eventManager;
    [SerializeField] private ParticleSystem ringEffect;

    [SerializeField] private int ringPoints;

    private void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            eventManager.OnIncreasedPoints(ringPoints);
            ringEffect.Play();
        }
    }
}
