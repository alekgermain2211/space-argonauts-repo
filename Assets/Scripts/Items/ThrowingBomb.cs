using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ThrowingBomb : MonoBehaviour
{
    [SerializeField] private float bombThrowSpeed;
    [SerializeField] private GameObject explosionAnim;
    private SphereCollider explosionCollider;
    private MeshRenderer bombRenderer;
    [SerializeField] private float bombTimer;
    [SerializeField] private float newBombRadius;
    void Start()
    {
        StartCoroutine(BombExplosion());
        AudioSystem.GetInstance().PlaySound(ESound.BOMB_EXPLOSION, transform.position);
        bombRenderer = GetComponent<MeshRenderer>();
        explosionCollider = GetComponent<SphereCollider>();
    }
    void Update()
    {
        transform.Translate(Vector3.forward * bombThrowSpeed * Time.deltaTime); 
    }

    private IEnumerator BombExplosion()
    {
        yield return new WaitForSeconds(bombTimer);
        bombThrowSpeed = 0;
        GameObject explosion = Instantiate(explosionAnim, transform.position, transform.rotation);
        EventSystem.GetInstance().TriggerEvent(EEvents.ON_BOMB_EXPLOSION, null);
        explosionCollider.radius = newBombRadius;
        bombRenderer.enabled = false;
        yield return new WaitForSeconds(0.5f);
        Destroy(explosion);
        Destroy(gameObject);
    }
}
