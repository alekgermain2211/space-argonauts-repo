using Cinemachine;
using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Burst.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Windows;
using Input = UnityEngine.Input;

public class PlayerControls : MonoBehaviour
{
    [SerializeField] private CinemachineDollyCart dollyCart;
    [SerializeField] Image reticle;
    [SerializeField] Camera mainCam;
    [SerializeField] Transform laserCanonPoint;
    [SerializeField] GameObject laserPrefab;
    [SerializeField] GameObject bombPrefab;
    [SerializeField] GameObject shipBody;
    [SerializeField] GameObject dialogueBox;
    [SerializeField] GameObject tutorialDialogueBox;
    [SerializeField] ParticleSystem shipDamageAnim;
    [SerializeField] GameObject spinShieldAnim;
    [SerializeField] ParticleSystem warpDriveAnim;
    [SerializeField] private GameObject laserSound;
    [SerializeField] private GameObject golemBoss;
    [SerializeField] private GameObject musicFadeSource;
    [SerializeField] private float soundFadeDelay;

    [SerializeField] private float lateralSpeed;
    [SerializeField] private float spinSpeed;
    [SerializeField] private float playerHealth;
    [SerializeField] private float newDollySpeed;
    [SerializeField] private float laserSpeed;
    [SerializeField] private float skyboxAim;
    [SerializeField] private float damageCooldown;
    [SerializeField] private float idleMovementSpeed;
    [SerializeField] private float idleMovementDelay;
    [SerializeField] private int damageToBoss;

    private BoxCollider shipCollider;
    private Animator spinAnim;
    private MeshRenderer shipRenderer;
    private GameObject laserClone;
    private GameObject bombClone;
    private CinemachineImpulseSource impulseSource;
    private AudioSource fadeSourceVolume;
    private bool attackEnabled = true;
    private bool isHit = false;
    private bool playerInvincibility = false;
    private bool golemTriggered = false;
    private bool isSpinning = false;
    private bool spinAudioPlaying = false;
    private bool inCutscene = false;
    private bool canTakeDamage = true;
    private bool warpAnimPlayed = false;
    private float timer = 0;
    private float musicFadeTimer = 0;
    private int bombCount;
    private int ignoreEnemyProjectiles;
    private int defaultPlayerLayer;

    void Start()
    {
        playerHealth = 6;
        bombCount = 0;
        defaultPlayerLayer = LayerMask.NameToLayer("Player");
        ignoreEnemyProjectiles = LayerMask.NameToLayer("InvinciblePlayer");
        spinAnim = GetComponent<Animator>();
        shipCollider = GetComponent<BoxCollider>();
        dollyCart = dollyCart.GetComponent<CinemachineDollyCart>();
        shipRenderer = shipBody.GetComponent<MeshRenderer>();
        impulseSource = GetComponent<CinemachineImpulseSource>();
        Time.timeScale = 1;
        if (musicFadeSource != null)
        {
            fadeSourceVolume = musicFadeSource.GetComponent<AudioSource>();
        }
    }

    void Update()
    {
        if (!warpAnimPlayed)
        {
            WarpdriveOnLevelStart();
            warpAnimPlayed = true;
        }
        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");

        if (!inCutscene)
        {
            ShipMovement(horizontalInput, verticalInput, lateralSpeed);
            ShipSpin(horizontalInput);
            ShipHorizontalRoll(horizontalInput, 30, 0.1f);
            ShipVerticalRoll(verticalInput, 30, 0.1f);
            ReticleAim();
        }
        IdleAnimation();
        ClampPosition();

        if ((Input.GetMouseButton(0)) && attackEnabled && !inCutscene)
        {
            if (!isHit)
            {
                StartCoroutine(LaserAttack());
            }
        }
        if (bombCount > 0 && Input.GetKeyDown(KeyCode.E) && !inCutscene)
        {
            BombAttack();
            bombCount--;
            EventSystem.GetInstance().TriggerEvent(EEvents.ON_BOMB_REMOVED_FROM_INVENTORY, null);
        }
    }

    private void WarpdriveOnLevelStart()
    {
        AudioSystem.GetInstance().PlaySound(ESound.PLAYER_HYPERDRIVE, transform.localPosition);
        StartCoroutine(WarpDriveAnimation());
    }

    private void IdleAnimation()
    {
        timer += Time.deltaTime;
        transform.Translate(Vector3.up * idleMovementSpeed * Time.deltaTime);
        if (timer > idleMovementDelay)
        {
            idleMovementSpeed *= -1;
            timer = 0;
        }
    }
    private void ReticleAim()
    {
        Vector3 mousePos = Input.mousePosition;
        reticle.transform.position = mousePos;
    }

    void ShipMovement(float Xaxis, float Yaxis, float shipSpeed)
    {
        transform.localPosition += (new Vector3(Xaxis, Yaxis, 0) * shipSpeed * Time.deltaTime);
    }

    private void ShipSpin(float Xinput)
    {
        if (Input.GetKey(KeyCode.LeftShift) && Xinput < 0)
        {
            if(!spinAudioPlaying)
            {
                AudioSystem.GetInstance().PlaySound(ESound.PLAYER_SHIELD, transform.localPosition);
                spinAudioPlaying = true;
            }
            spinShieldAnim.SetActive(true);
            gameObject.layer = ignoreEnemyProjectiles;
            lateralSpeed = spinSpeed;
            spinAnim.enabled = true;
            spinAnim.SetBool("isSpinLeft", true);
        }
        else if (Input.GetKey(KeyCode.LeftShift) && !isSpinning)
        {
            if (!spinAudioPlaying)
            {
                AudioSystem.GetInstance().PlaySound(ESound.PLAYER_SHIELD, transform.localPosition);
                spinAudioPlaying = true;
            }
            spinShieldAnim.SetActive(true);
            gameObject.layer = ignoreEnemyProjectiles;
            lateralSpeed = spinSpeed;
            spinAnim.enabled = true;
            spinAnim.SetBool("isSpinLeft", false);
        }
        else
        {
            spinShieldAnim.SetActive(false);
            gameObject.layer = defaultPlayerLayer;
            spinAnim.enabled = false;
            spinAudioPlaying = false;
            lateralSpeed = 100;
        }   
    }
    private void DecreaseHealth()
    {
        if (isHit)
        {
            playerHealth--;
            shipDamageAnim.Play();
            EventSystem.GetInstance().TriggerEvent(EEvents.ON_DECREASED_HEALTH, null);
        }
        if (playerHealth == 0)
        {
            StartCoroutine(OnDeath());
        }
    }

    private void CameraShake()
    {
        if (impulseSource != null)
        {
            impulseSource.GenerateImpulse();
        }
    }

    private void OnTriggerEnter(Collider collision)
    {
        if (gameObject.layer != ignoreEnemyProjectiles)
        {
            if (collision.gameObject.tag == "EnemyProjectile" || collision.gameObject.tag == "SiegeWeaponProjectile" || collision.gameObject.tag == "WallHitBox")
            {
                CameraShake();
                StartCoroutine(PlayerDamage());
            }
        }
        if (collision.gameObject.tag == "FallingRuins" || collision.gameObject.tag == "Column" || collision.gameObject.tag == "MeteorRain" || collision.gameObject.tag == "Meteorite" || collision.gameObject.tag == "Tornado")
        {
            CameraShake();
            StartCoroutine(PlayerDamage());
        }

        if (collision.gameObject.tag == "WarpSpeedTrigger")
        {
            AudioSystem.GetInstance().PlaySound(ESound.PLAYER_HYPERDRIVE, transform.localPosition);
            warpDriveAnim.Play();
            dollyCart.GetComponent<CinemachineDollyCart>().m_Speed = newDollySpeed;
            dialogueBox.SetActive(true);
        }
        if (collision.gameObject.tag == "GolemTrigger" && !golemTriggered)
        {
            golemTriggered = true;
            EventSystem.GetInstance().TriggerEvent(EEvents.ON_GOLEM_EVENT, null);
            golemTriggered = false;
            EventSystem.GetInstance().TriggerEvent(EEvents.ON_METEOR_EVENT, null);
        }
        if (collision.gameObject.tag == "StageOneEndTrigger")
        {
            StartCoroutine(AudioFadeOutLerp());
        }
        if (collision.gameObject.tag == "StageTwoEndTrigger")
        {
            dialogueBox.SetActive(true);
            inCutscene = true;
            dollyCart.m_Speed = newDollySpeed;
            transform.rotation = new Quaternion(0, 180, 0, 0);
            reticle.enabled = false;
            EventSystem.GetInstance().TriggerEvent(EEvents.ON_LEVEL_TWO_END, null);
        }
        if (collision.gameObject.tag == "StageTwoEndPortalTrigger")
        {
            StartCoroutine(AudioFadeOutLerp());
            AudioSystem.GetInstance().PlaySound(ESound.PORTAL_ACTIVATION, transform.localPosition);
            EventSystem.GetInstance().TriggerEvent(EEvents.ON_LEVEL_END, null);
            EventSystem.GetInstance().TriggerEvent(EEvents.ON_SHOW_END_TEXT, null);
            AudioSystem.GetInstance().PlaySound(ESound.LEVEL_COMPLETE, transform.position);
        }
        if (collision.gameObject.tag == "DialogueTrigger")
        {
            dialogueBox.SetActive(true);
        }
        if (collision.gameObject.tag == "TutorialTrigger")
        {
            tutorialDialogueBox.SetActive(true);
        }
    }
    private IEnumerator OnDeath()
    {
        AudioSystem.GetInstance().PlaySound(ESound.PLAYER_DEATH, transform.localPosition);
        EventSystem.GetInstance().TriggerEvent(EEvents.ON_DEATH, null);
        dollyCart.m_Speed = 50;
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
        if (transform.localPosition.x <= -80)
        {
            transform.localPosition = new Vector3(-80, transform.localPosition.y, transform.localPosition.z);
        }
        if (transform.localPosition.x >= 80)
        {
            transform.localPosition = new Vector3(80, transform.localPosition.y, transform.localPosition.z);
        }
        if (transform.localPosition.y <= -50)
        {
            transform.localPosition = new Vector3(transform.localPosition.x, -50, transform.localPosition.z);
        }
        if (transform.localPosition.y >= 50)
        {
            transform.localPosition = new Vector3(transform.localPosition.x, 50, transform.localPosition.z);
        }
    }
    private IEnumerator PlayerDamage()
    {
        AudioSystem.GetInstance().PlaySound(ESound.PLAYER_DAMAGE, gameObject.transform.position, 1f);
        playerInvincibility = true;
        StartCoroutine(DamageAnimation());
        if (playerInvincibility)
        {
            shipCollider.enabled = false;
            isHit = true;
            DecreaseHealth();
        }
        yield return new WaitForSeconds(2f);
        playerInvincibility = false;
        shipCollider.enabled = true;
        isHit = false;
        shipDamageAnim.Stop();
    }

    private IEnumerator DamageAnimation()
    {
        for (int i = 0; i < 5; i++)
        {
            shipBody.SetActive(false);
            yield return new WaitForSeconds(0.1f);
            shipBody.SetActive(true);
            shipRenderer.material.color = new Color(1, 0, 0, 1);
            yield return new WaitForSeconds(0.1f);
            shipRenderer.material.color = new Color(1, 1, 1, 1);
        }
    }
    private IEnumerator LaserAttack()
    {
        Vector3 aimPoint;
        attackEnabled = false;
        Vector3 viewportPos = mainCam.ScreenToViewportPoint(Input.mousePosition);
        Ray raycast = mainCam.ViewportPointToRay(viewportPos);
        Vector3 origin = raycast.origin + transform.position;
        if (Physics.Raycast(raycast, out RaycastHit info, Mathf.Infinity))
        {
            if (info.collider.CompareTag("Enemy"))
            {
                info.transform.GetComponent<EnemyBehaviour>().DamageTaken(1);

            }
            if (info.collider.CompareTag("Golem"))
            {
                if (canTakeDamage)
                {
                    golemBoss.GetComponent<GolemBehaviour>().OnLosingHealth(damageToBoss);
                    golemBoss.GetComponent<GolemBehaviour>().HitAnimation();
                    canTakeDamage = false;
                    StartCoroutine(DamageCooldown());
                }
            }
        }

        for (int i = 0; i < 3; i++)
        {
            AudioSystem.GetInstance().PlaySound(ESound.PLAYER_LASER, transform.position, 0.25f);
            aimPoint = raycast.origin + raycast.direction * skyboxAim;
            Vector3 reticleAim = (aimPoint - laserCanonPoint.position).normalized;
            laserClone = Instantiate(laserPrefab, laserCanonPoint.position, Quaternion.identity);
            laserClone.transform.LookAt(aimPoint);
            Rigidbody laserBody = laserClone.GetComponent<Rigidbody>();
            laserBody.velocity = reticleAim.normalized * laserSpeed;
            Destroy(laserClone, 3);
            yield return new WaitForSeconds(0.15f);
        }
        attackEnabled = true;
    }
    private IEnumerator DamageCooldown()
    {
        yield return new WaitForSeconds(damageCooldown);
        canTakeDamage = true;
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
    private IEnumerator WarpDriveAnimation()
    {
        warpDriveAnim.Play();
        yield return new WaitForSeconds(2.5f);
        warpDriveAnim.Stop();
    }
    private IEnumerator AudioFadeOutLerp()
    {
        if (musicFadeSource != null)
        {
            float volumeStartValue = fadeSourceVolume.volume;
            float volumeEndValue = 0;
            
            while (musicFadeTimer < soundFadeDelay)
            {
                fadeSourceVolume.volume = Mathf.Lerp(volumeStartValue, volumeEndValue, musicFadeTimer / soundFadeDelay);
                musicFadeTimer += Time.deltaTime;
                yield return null;
            }
            fadeSourceVolume.volume = volumeEndValue;
        }
    }
}
