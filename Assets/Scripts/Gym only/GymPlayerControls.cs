using Cinemachine;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GymPlayerControls : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private float playerHealth;
    [SerializeField] GameObject laserPrefab;
    [SerializeField] GameObject bombPrefab;
    [SerializeField] GameObject shipBody;
    [SerializeField] private AudioSource laserSound;
    [SerializeField] private Vector3 offset;
    private Animator spinAnim;
    private GameObject laserClone;
    private GameObject bombClone;

    private bool attackEnabled = true;
    private bool isHit = false;
    private bool playerInvincibility = false;

    private Renderer playerColour;

    private Color shipDefaultColour;

    private int bombCount = 0;

    void Start()
    {
        shipDefaultColour = shipBody.GetComponent<Renderer>().material.color;
        playerColour = shipBody.GetComponent<Renderer>();
    }
    void Update()
    {
        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");
        
        ShipMovement(horizontalInput, verticalInput, speed);
        ShipHorizontalRoll(horizontalInput, 30, 0.1f);
        ShipVerticalRoll(verticalInput, 30, 0.1f);
        ClampPosition();


        if (Input.GetKeyDown(KeyCode.Space) && attackEnabled || (Input.GetMouseButtonDown(0)) && attackEnabled)
        {
            StartCoroutine(LaserAttack());
        }
        if (bombCount > 0 && Input.GetKeyDown(KeyCode.E))
        {
            BombAttack();
            bombCount--;
            EventSystem.GetInstance().TriggerEvent(EEvents.ON_BOMB_REMOVED_FROM_INVENTORY, null);
        }
    }

    void ShipMovement(float Xaxis, float Yaxis, float shipSpeed)
    {
        transform.localPosition += (new Vector3(Xaxis, Yaxis, 0) * shipSpeed * Time.deltaTime);
    }

    void shipSpin(float Xinput)
    {
        if (Input.GetKey(KeyCode.LeftShift) && Xinput < 0)
        {
            speed = 150;
            spinAnim.enabled = true;
            spinAnim.SetBool("isSpinLeft", true);
        }
        else if (Input.GetKey(KeyCode.LeftShift))
        {
            speed = 150;
            spinAnim.enabled = true;
            spinAnim.SetBool("isSpinLeft", false);
        }
        else
        {
            spinAnim.enabled = false;
            speed = 100;
        }
    }
    private void DecreaseHealth()
    {
        if (isHit)
        {
            playerHealth--;
            EventSystem.GetInstance().TriggerEvent(EEvents.ON_DECREASED_HEALTH, null);
        }
        if (playerHealth == 0)
        {
            StartCoroutine(OnDeath());
        }
    }

    private void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.tag == "EnemyProjectile" || collision.gameObject.tag == "SiegeWeaponProjectile")
        {
            StartCoroutine(PlayerDamage());
        }
    }

    private IEnumerator OnDeath()
    {
        Debug.Log("Player is dead");
        EventSystem.GetInstance().TriggerEvent(EEvents.ON_DEATH, null);
        for (int i = 0; i < 8; i++)
        {
            yield return new WaitForSeconds(0.02f);
            playerColour.material.color = Color.red;

            yield return new WaitForSeconds(0.02f);
            playerColour.material.color = Color.white;
        }
        yield return new WaitForSeconds(0.3f);
        Destroy(gameObject);

    }

    void ShipHorizontalRoll(float Axis, float maxRoll, float lerpTime)
    {
        Vector3 targetEulerAngles = transform.localEulerAngles;
        transform.localEulerAngles = new Vector3(targetEulerAngles.x, targetEulerAngles.y, Mathf.LerpAngle(targetEulerAngles.z, -Axis * maxRoll, lerpTime));
    }

    void ShipVerticalRoll(float Axis, float maxRoll, float lerpTime)
    {
        Vector3 targetEulerAngles = transform.localEulerAngles;
        transform.localEulerAngles = new Vector3(Mathf.LerpAngle(targetEulerAngles.x, -Axis * maxRoll, lerpTime), targetEulerAngles.y, targetEulerAngles.z);
    }

    void ClampPosition()
    {
        if (transform.localPosition.x <= -60)
        {
            transform.localPosition = new Vector3(-60, transform.localPosition.y, transform.localPosition.z);
        }
        if (transform.localPosition.x >= 60)
        {
            transform.localPosition = new Vector3(60, transform.localPosition.y, transform.localPosition.z);
        }
        if (transform.localPosition.y <= -30)
        {
            transform.localPosition = new Vector3(transform.localPosition.x, -30, transform.localPosition.z);
        }
        if (transform.localPosition.y >= 30)
        {
            transform.localPosition = new Vector3(transform.localPosition.x, 30, transform.localPosition.z);
        }
    }
    private IEnumerator PlayerDamage()
    {
        playerInvincibility = true;

        if (playerInvincibility)
        {
            GetComponent<BoxCollider>().enabled = false;
            isHit = true;
            DecreaseHealth();
        }

        for (int i = 0; i < 4; i++)
        {
            yield return new WaitForSeconds(0.08f);
            playerColour.material.color = Color.red;

            yield return new WaitForSeconds(0.08f);
            playerColour.material.color = Color.white;
        }
        yield return new WaitForSeconds(0.08f);
        playerColour.material.color = shipDefaultColour;

        playerInvincibility = false;
        yield return new WaitForSeconds(0.08f);
        GetComponent<BoxCollider>().enabled = true;
        isHit = false;
    }
    private IEnumerator LaserAttack()
    {
        attackEnabled = false;
        for (int i = 0; i < 3; i++)
        {
            GameObject crosshair = GameObject.FindGameObjectWithTag("Crosshair");
            laserClone = Instantiate(laserPrefab, transform.position, transform.rotation);
            laserSound.Play();

            laserClone.transform.parent = crosshair.transform.parent;

            Vector3 laserPosition = transform.position;
            Vector3 crosshairAim = crosshair.transform.position - laserPosition;
            Rigidbody laserBody = laserClone.GetComponent<Rigidbody>();
            laserBody.velocity = crosshairAim.normalized * 200;
            Destroy(laserClone, 3);
            yield return new WaitForSeconds(0.1f);
        }
        attackEnabled = true;

    }
    private void BombAttack()
    {
        Vector3 bombSpawnPosition = new Vector3(transform.position.x, transform.position.y, transform.position.z);
        bombClone = Instantiate(bombPrefab, bombSpawnPosition, transform.rotation);
        bombClone.transform.parent = transform.parent;
    }
    public void BombAmount()
    {
        if (bombCount < 3)
        {
            bombCount++;
            EventSystem.GetInstance().TriggerEvent(EEvents.ON_BOMB_ADDED_TO_INVENTORY, null);
        }
    }
}
