using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TotorialRing : MonoBehaviour
{
    [SerializeField] private ParticleSystem greenLight;
    void Start()
    {
        StartCoroutine(GreenLightOnRepeat());
    }
    private IEnumerator GreenLightOnRepeat()
    {
        for (int i = 0; i < 100; i++)
        {
            greenLight.Play();
            yield return new WaitForSeconds(1f);
        }
    }
}
