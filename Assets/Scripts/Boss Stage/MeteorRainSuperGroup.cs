using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MeteorRainSuperGroup : MonoBehaviour
{
    [SerializeField] private float destroyTimer;
    void Start()
    {
        StartCoroutine(DestroyTimer());
    }
    private IEnumerator DestroyTimer()
    {
        yield return new WaitForSeconds(destroyTimer);
        Destroy(gameObject);
    }
}
