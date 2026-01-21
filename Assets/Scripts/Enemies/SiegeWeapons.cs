using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class SiegeWeapons : MonoBehaviour
{
    [SerializeField] private GameObject siegeLaserPrefab;
    private GameObject siegeProjectileClone;
    private Coroutine projectiles;

    [SerializeField] private GameObject playerShip;
    [SerializeField] private GameObject turretHead;
    [SerializeField] private float distanceToShoot;
    [SerializeField] private float speed;
    [SerializeField] private float projectileSpeed;

    private float time = 0;
    
    [SerializeField] private float delay = 2;

    private void Update()
    {
        if(playerShip != null)
        {
            transform.LookAt(playerShip.transform.position);
            Attack();
            VerticalMovement();
        }
    }

    private void VerticalMovement()
    {
        time += Time.deltaTime;
        transform.position += Vector3.up * speed * Time.deltaTime;
        if (time > delay)
        {
            speed *= -1;
            time = 0;
        }   
    }

    private void Attack()
    {
        if (projectiles != null)
        {
            return;
        }
        float distance = Vector3.Distance(playerShip.transform.position, transform.position);
        if (distance <= distanceToShoot)
        {
            projectiles = StartCoroutine(ProjectileAttack());
        }
    }


    private IEnumerator ProjectileAttack()
    {
        for (int i = 0; i < 3; i++)
        {
            ShootProjectile();
            yield return new WaitForSeconds(1f);
        }
    }

    private void ShootProjectile()
    {
        AudioSystem.GetInstance().PlaySound(ESound.TURRET_PROJECTILE, transform.position);
        GameObject target = GameObject.FindGameObjectWithTag("Player");

        siegeProjectileClone = Instantiate(siegeLaserPrefab, turretHead.transform.position, transform.rotation);
        if (target != null)
        {
            siegeProjectileClone.transform.parent = target.transform.parent;
        }
        Vector3 siegePosition = turretHead.transform.position;
        Vector3 siegeAim = target.transform.position - siegePosition;
        Rigidbody siege = siegeProjectileClone.GetComponent<Rigidbody>();
        siege.velocity = siegeAim.normalized * projectileSpeed;
        Destroy(siegeProjectileClone, 5);
    }
}

