using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IntroRings : MonoBehaviour
{
    [SerializeField] private ParticleSystem ringVFX;
    void Start()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        ringVFX.Play();
    }
}
