using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelStartShip : MonoBehaviour
{
    [SerializeField] private float shipSpeed;
    [SerializeField] private ParticleSystem implosionVFX;
    void Update()
    {
        StartCoroutine(ShipStart());
        StartCoroutine(VFXTimer());
    }
    private IEnumerator ShipStart()
    {
        yield return new WaitForSeconds(7.5f);
        transform.Translate(Vector3.forward * shipSpeed * Time.deltaTime);
        yield return new WaitForSeconds(0.35f);
        transform.rotation = Quaternion.Euler(-10, 0, 0);
    }
    private IEnumerator VFXTimer()
    {
        yield return new WaitForSeconds(5f);
        implosionVFX.Play();
    }
}
