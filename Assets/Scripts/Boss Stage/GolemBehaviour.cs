using Cinemachine;
using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class GolemBehaviour : MonoBehaviour
{
    EventManager eventManager;
    private GolemState currentState;
    public event Action<int> OnHealthChanged;
    public Animator anim;
    public Collider golemCollider;
    [SerializeField] public int golemHealth;
    [SerializeField] public float stompDelay;
    [SerializeField] private GameObject meteorSpwanPosition;
    [SerializeField] public RuntimeAnimatorController hitAnim;
    [SerializeField] public RuntimeAnimatorController idleAnim;
    [SerializeField] public RuntimeAnimatorController attackAnim;
    [SerializeField] public RuntimeAnimatorController backRunAnim;   
    [SerializeField] private GameObject meteorRainAttackPrefab;
    [SerializeField] private GameObject golemMesh;
    [SerializeField] public GameObject golemHealthBar;
    public GameObject endCutscene;
    public CinemachineImpulseSource impulseSource;
    public SkinnedMeshRenderer[] golemColor;
    private GameObject meteorRainClone;

    private void Start()
    {
        eventManager = FindObjectOfType<EventManager>();
        anim = GetComponent<Animator>();
        currentState = new GolemIdle(this);
        golemColor = golemMesh.GetComponentsInChildren<SkinnedMeshRenderer>();
        impulseSource = GetComponent<CinemachineImpulseSource>();
        StartCoroutine(FallingRuinsAttack());
    }

    public void GolemIdleColor()
    {
        foreach (SkinnedMeshRenderer golemMaterial in golemColor)
        {
            golemMaterial.material.color = Color.white;
        }
    }

    public void CameraShake()
    {
        if(impulseSource != null)
        {
            impulseSource.GenerateImpulse();
        }
    }

    private void Update()
    {
        currentState.Execute();
    }

    public void OnDeath()
    {
        eventManager.OnIncreasedPoints(9999);
    }

    public void ChangeState(GolemState states)
    {
        currentState = states;
    }
    public void OnLosingHealth(int value)
    {
        golemHealth -= value;
        OnHealthChanged?.Invoke(golemHealth);
    }

    public virtual void HitAnimation()
    {
        currentState.HitAnimation();
    }

    public void MeteorAttack()
    {
        foreach (SkinnedMeshRenderer golemMaterial in golemColor)
        {
            golemMaterial.material.color = new Color(0.3f, 0, 1, 1);
        }
        if (meteorRainClone == null)
        {
            meteorRainClone = Instantiate(meteorRainAttackPrefab, meteorSpwanPosition.transform.position, Quaternion.identity);
        }
    }
    private IEnumerator FallingRuinsAttack()
    {
        yield return new WaitForSeconds(5f);
        EventSystem.GetInstance().TriggerEvent(EEvents.ON_FALLING_RUINS_EVENT, null);
    }

}
