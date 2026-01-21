using Cinemachine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Net;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class EventManager : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private GameObject playerShip;

    [Header("Stage 1")]
    [SerializeField] private GameObject planet;
    [SerializeField] private GameObject bigGalaxy;
    [SerializeField] private GameObject archesTop;
    [SerializeField] private GameObject archesBottom;
    [SerializeField] private GameObject fighterGroup;
    [SerializeField] private GameObject fighterGroupPrefab;
    [SerializeField] private GameObject asteroidBelt;
    [SerializeField] private float planetRotateSpeed;
    [SerializeField] private float archesRotateSpeed;
    [SerializeField] private float bigGalaxyRotateSpeed;
    [SerializeField] private float greekRuinsRotateSpeed;
    [SerializeField] private float fighterGroupSpeed;
    [SerializeField] private float asteroidBeltRotateSpeed;

    [Header("Stage 2")]
    [SerializeField] private GameObject golemPrefab;
    [SerializeField] private GameObject golemSpawner;
    [SerializeField] private GameObject meteorRainGroup;
    [SerializeField] private GameObject stage2EndLevelCam;
    [SerializeField] private GameObject levelTwoFightersSpawner;
    [SerializeField] private GameObject greekRuinsGroup;

    [Header("Boss Stage")]
    [SerializeField] private GameObject fallingRuinsSpawner;
    [SerializeField] private GameObject fallingRuinsPrefab;
    [SerializeField] private GameObject demoEndUI;
    [SerializeField] private ParticleSystem fallingRuinsExplosion;

    [Header("Fade In/Out Lerp")]
    [SerializeField] private float fadeEndValue;
    [SerializeField] private float fadeDuration;
    [SerializeField] private Image fadeObject;
    [SerializeField] private Image stageEndScreen;
    [SerializeField] private GameObject loadscreenObject;
    [SerializeField] private Color fadeColor;

    private GameObject golemInstance;
    private GameObject fightersInstance;
    private GameObject fallingRuinsInstance;
    private List<GameObject> fallingRuinsGroup;
    private Coroutine fadeLerp;
    private bool playerDead = false;
    private int points;
    public event Action<int> onPointsChanged;
    public event Action<int> onAddedPoints;
    private float ruinsPosX;
    private float spawnTime;
    private Vector3 spawnerPosition;

    void Start()
    {
        fallingRuinsGroup = new List<GameObject>();
        fadeLerp = StartCoroutine(FadeInAndOutLerp(fadeObject, 0, 1f));
        EventSystem.GetInstance().SubscribeTo(EEvents.ON_BOMB_EXPLOSION, ExplosionLerp);
        EventSystem.GetInstance().SubscribeTo(EEvents.ON_METEOR_EVENT, MeteorRainActivation);
        EventSystem.GetInstance().SubscribeTo(EEvents.ON_LEVEL_END, EndLevelLerp);
        EventSystem.GetInstance().SubscribeTo(EEvents.ON_DEATH, ConfirmPlayerDeath);
        EventSystem.GetInstance().SubscribeTo(EEvents.ON_LEVEL_TWO_END, OnActivatingStageTwoCamera);
        EventSystem.GetInstance().SubscribeTo(EEvents.ON_GOLEM_EVENT, GolemSpawn);
        EventSystem.GetInstance().SubscribeTo(EEvents.ON_FALLING_RUINS_EVENT, FallingRuinsSpawn);
        EventSystem.GetInstance().SubscribeTo(EEvents.ON_DEMO_END, DemoEndUIDisplay);
        EventSystem.GetInstance().SubscribeTo(EEvents.ON_FIGHTERS_SPAWN, StageTwoFightersSpawn);
        EventSystem.GetInstance().SubscribeTo(EEvents.ON_LOADING_SCORE, LoadScorePoints);
        EventSystem.GetInstance().SubscribeTo(EEvents.ON_DISABLING_COLLIDER, DisableShipCollider);
    }

    private void OnDestroy()
    {
        EventSystem.GetInstance().UnsubscribeTo(EEvents.ON_BOMB_EXPLOSION, ExplosionLerp);
        EventSystem.GetInstance().UnsubscribeTo(EEvents.ON_METEOR_EVENT, MeteorRainActivation);
        EventSystem.GetInstance().UnsubscribeTo(EEvents.ON_LEVEL_END, EndLevelLerp);
        EventSystem.GetInstance().UnsubscribeTo(EEvents.ON_DEATH, ConfirmPlayerDeath);
        EventSystem.GetInstance().UnsubscribeTo(EEvents.ON_LEVEL_TWO_END, OnActivatingStageTwoCamera);
        EventSystem.GetInstance().UnsubscribeTo(EEvents.ON_GOLEM_EVENT, GolemSpawn);
        EventSystem.GetInstance().UnsubscribeTo(EEvents.ON_FALLING_RUINS_EVENT, FallingRuinsSpawn);
        EventSystem.GetInstance().UnsubscribeTo(EEvents.ON_DEMO_END, DemoEndUIDisplay);
        EventSystem.GetInstance().UnsubscribeTo(EEvents.ON_FIGHTERS_SPAWN, StageTwoFightersSpawn);
        EventSystem.GetInstance().UnsubscribeTo(EEvents.ON_LOADING_SCORE, LoadScorePoints);
        EventSystem.GetInstance().UnsubscribeTo(EEvents.ON_DISABLING_COLLIDER, DisableShipCollider);
    }

    private void Update()
    {
        PlanetRotation();
        BigGalaxyRotation();
        TopArchesRotation();
        BottomArchesRotation();
        FighterGroupMovement();
        AsteroidBeltRotation();
        GreekRuinsRotation();

        if (playerDead)
        {
            StartCoroutine(FadeInAndOutLerp(fadeObject, 1, 2));
        }
    }
    private void PlanetRotation()
    {
        planet.transform.Rotate(0, 1 * planetRotateSpeed * Time.deltaTime, 0);
    }
    private void TopArchesRotation()
    {
        archesTop.transform.Rotate(0, 0, 1 * archesRotateSpeed * Time.deltaTime);
    }
    private void BottomArchesRotation()
    {
        archesBottom.transform.Rotate(0, 0, 1 * archesRotateSpeed * Time.deltaTime);
    }
    private void BigGalaxyRotation()
    {
        bigGalaxy.transform.Rotate(0, -1 * bigGalaxyRotateSpeed * Time.deltaTime, 0);
    }
    private void AsteroidBeltRotation()
    {
        asteroidBelt.transform.Rotate(0, 1 * asteroidBeltRotateSpeed * Time.deltaTime, 0);
    }
    private void GreekRuinsRotation()
    {
        greekRuinsGroup.transform.Rotate(-1 * greekRuinsRotateSpeed * Time.deltaTime, 0, 0);
    }
    private void FighterGroupMovement()
    {
        fighterGroup.transform.position += Vector3.up * fighterGroupSpeed * Time.deltaTime;
    }
    private void GolemSpawn(Dictionary<string, object> newValue)
    {
        if (golemInstance == null)
        {
            golemInstance = Instantiate(golemPrefab, golemSpawner.transform.position, Quaternion.identity);
            golemInstance.transform.rotation = new Quaternion(0, -1, 0, 0);
        }
    }
    private void FallingRuinsSpawn(Dictionary<string, object> newValue)
    {

        StartCoroutine(FallingRuins());
    }
    private IEnumerator FallingRuins()
    {
        if (playerShip != null)
        {
            while (true)
            {

                for (int i = 0; i <= 4; i++)
                {
                    spawnTime = Random.Range(0, 2);
                    yield return new WaitForSeconds(spawnTime);
                    ruinsPosX = Random.Range(-80, 80);
                    spawnerPosition = new Vector3(ruinsPosX, 75, 75);
                    fallingRuinsInstance = Instantiate(fallingRuinsPrefab, fallingRuinsSpawner.transform.position, Quaternion.identity);
                    fallingRuinsInstance.transform.parent = playerShip.transform.parent;
                    fallingRuinsInstance.transform.localPosition = spawnerPosition;
                }
                yield return new WaitForSeconds(3f);
            }
        }
    }
    private void MeteorRainActivation(Dictionary<string, object> newValue)
    {
        meteorRainGroup.SetActive(true);
    }

    private void OnActivatingStageTwoCamera(Dictionary<string, object> newValue)
    {
        stage2EndLevelCam.SetActive(true);
    }
    private IEnumerator FadeInAndOutLerp(Image fadeObject, float endValue, float duration)
    {
        float elapsed = 0;
        float startValue = fadeObject.color.a;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float newAlpha = Mathf.Lerp(startValue, endValue, elapsed / duration);
            fadeObject.color = fadeColor;
            fadeObject.color = new Color(fadeObject.color.r, fadeObject.color.g, fadeObject.color.b, newAlpha);
            yield return null;
        }
    }
    private void EndLevelLerp(Dictionary<string, object> newValue)
    {
        if(loadscreenObject != null)
        {
            loadscreenObject.SetActive(true);
        }
        StartCoroutine(FadeInAndOutLerp(stageEndScreen, fadeEndValue, fadeDuration));
    }
    private void ExplosionLerp(Dictionary<string, object> newValue)
    {
        fadeObject.color = Color.white;
        StartCoroutine(FadeInAndOutLerp(fadeObject, 0, 0.5f));
    }

    public void LoadScorePoints(Dictionary<string, object> newValue)
    {
        SaveData loadData = SaveSystem.Load();

        points = loadData.playerScore;
    }

    public void OnIncreasedPoints(int newPoints)
    {
        points += newPoints;
        onPointsChanged?.Invoke(points);
        onAddedPoints?.Invoke(newPoints);
    }

    public void DisableShipCollider(Dictionary<string, object> newValue)
    {
        playerShip.GetComponent<BoxCollider>().enabled = false;
    }

    public void ConfirmPlayerDeath(Dictionary<string, object> newValue)
    {
        playerDead = true;
    }

    private void DemoEndUIDisplay(Dictionary<string, object> newValue)
    {
        demoEndUI.SetActive(true);
    }

    private void StageTwoFightersSpawn(Dictionary<string, object> newValue)
    {
        if (fightersInstance == null)
        {
            fightersInstance = Instantiate(fighterGroupPrefab, levelTwoFightersSpawner.transform.position, Quaternion.identity);
        }
        fighterGroupPrefab.transform.Translate(Vector3.left * fighterGroupSpeed * Time.deltaTime);
    }
}
