using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public class FloatingBomb : MonoBehaviour
{
    private float time;
    [SerializeField] private float floatSpeed;
    [SerializeField] private float delay;
    [SerializeField] private ParticleSystem particles;

    void Update()
    {
        time += Time.deltaTime;
        transform.Translate(Vector3.up * floatSpeed * Time.deltaTime);
        if (time > delay)
        {
            floatSpeed *= -1;
            time = 0;
        } 
    }
    
    private void OnTriggerEnter(Collider other)
    {
        PlayerControls player = other.GetComponent<PlayerControls>();
        if (player != null)
        { 
            AudioSystem.GetInstance().PlaySound(ESound.BOMB_ACQUIRED, transform.position);
            player.BombAmount();
            Destroy(gameObject);
        }
    }
}
