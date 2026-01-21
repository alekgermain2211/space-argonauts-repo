using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyBehaviour : MonoBehaviour
{
    [SerializeField] private GameObject enemyGroup;
    [SerializeField] private GameObject alien;
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private ParticleSystem enemyElectricity;
    [SerializeField] private ParticleSystem enemyExplosion;
    [SerializeField] private float rotateSpeed;
    [SerializeField] private int enemyDamage;
    [SerializeField] private int enemyPoints;
    [SerializeField] private float timer;
    [SerializeField] private float delay;
    [SerializeField] private float torque;
    [SerializeField] private float force;
    [SerializeField] private float distanceToShoot;
    [SerializeField] private int bombDamage;

    EventManager eventManager;
    private SphereCollider col;
    private Rigidbody body;
    private GameObject projectileClone;
    private bool isEnemyDead = false;
    private bool enemyInvincibility = false;

    private Animation anim;

    void Start()
    {
        StartCoroutine(ProjectileAttack());
        eventManager = (EventManager)FindObjectOfType(typeof(EventManager));
        col = GetComponent<SphereCollider>();
        anim = alien.GetComponent<Animation>();
        body = GetComponent<Rigidbody>();
        anim.wrapMode = WrapMode.Loop;
        anim.Play();
    }

    private void Update()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null && projectileClone != null && projectileClone.transform.localPosition.z < player.transform.localPosition.z - 10f)
        {
            Destroy(projectileClone);
        }
    }

    private IEnumerator OnDeath()
    {
        if (AudioSystem.GetInstance() == null)
        {
            AudioSystem.GetInstance().PlaySound(ESound.ENEMY_DEATH, transform.localPosition);
        }
        col.enabled = false;
        body.AddTorque(new Vector3(0, torque, 0), ForceMode.Impulse);
        body.AddForce(transform.forward * -1 * force, ForceMode.Impulse);
        body.useGravity = true;
        transform.parent = null;
        enemyElectricity.Play();
        enemyExplosion.Play();
        yield return new WaitForSeconds(3f);
        Destroy(gameObject);
    }

    public void DamageTaken(int damage)
    {
        enemyInvincibility = true;
        if (enemyInvincibility)
        {
            GetComponent<Collider>().enabled = false;
        }
        enemyDamage += damage;
        enemyInvincibility = false;
        GetComponent<Collider>().enabled = true;
        if (enemyDamage >= 1)
        {
            eventManager.OnIncreasedPoints(enemyPoints);
            StartCoroutine(OnDeath());
            isEnemyDead = true;
        }
    }

    public void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.tag == "ThrowingBomb")
        {
            DamageTaken(bombDamage);
        }
    }

    private IEnumerator ProjectileAttack()
    {
        if (!isEnemyDead)
        {
            for (int i = 0; i <= 100; i++)
            {
                yield return new WaitForSeconds(2f);
                ShootProjectile();
                yield return new WaitForSeconds(2f);
            }
        }
        else
        {
            yield return null;
        }
    }

    private void ShootProjectile()
    {
        GameObject playerTarget = GameObject.FindGameObjectWithTag("Player");
        if (playerTarget != null)
        {
            float distance = Vector3.Distance(playerTarget.transform.position, transform.position);

            if (playerTarget != null && distance <= distanceToShoot)
            {
                if (AudioSystem.GetInstance() != null)
                {
                    AudioSystem.GetInstance().PlaySound(ESound.ENEMY_PROJECTILE, transform.localPosition);
                }

                projectileClone = Instantiate(projectilePrefab, transform.position, transform.rotation);
                projectileClone.transform.parent = playerTarget.transform.parent;

                Vector3 enemyPosition = transform.position;
                Vector3 enemyAim = playerTarget.transform.position - enemyPosition;
                Rigidbody projectileBody = projectileClone.GetComponent<Rigidbody>();
                projectileBody.velocity = enemyAim.normalized * 100;
                Destroy(projectileClone, 4);
            }
        }
    }
}