using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;

public class EndCutsceneManager : MonoBehaviour
{
    [SerializeField] private CinemachineDollyCart cart;
    [SerializeField] private CinemachineVirtualCamera cutsceneShipCam;
    [SerializeField] private GameObject gameplayCamera;
    [SerializeField] private GameObject virtualCam1;
    [SerializeField] private GameObject virtualCam2;
    [SerializeField] private GameObject virtualCam3;
    [SerializeField] private GameObject golemBoss;
    [SerializeField] private GameObject golemForCutscene;
    [SerializeField] private GameObject gameUI;
    [SerializeField] private GameObject dialogueBox;
    [SerializeField] private AudioSource titanStomps;
    [SerializeField] private float golemSpeed;
    private void Start()
    {
        golemBoss.SetActive(false);
        gameplayCamera.SetActive(false);
        StartCoroutine(CameraCuts());
    }
    void Update()
    {
        golemForCutscene.transform.Translate(Vector3.forward * golemSpeed * Time.deltaTime);
    }
    private IEnumerator CameraCuts()
    {
        titanStomps.Play();
        yield return new WaitForSeconds(2f);
        virtualCam1.SetActive(false);
        virtualCam2.SetActive(true);
        dialogueBox.SetActive(true);
        yield return new WaitForSeconds(5f);
        virtualCam2.SetActive(false);
        virtualCam3.SetActive(true);
        yield return new WaitForSeconds(6f);
        AudioSystem.GetInstance().PlaySound(ESound.LEVEL_COMPLETE, transform.position);
        titanStomps.Stop();
        TriggeringEvents();

    }

    private void TriggeringEvents()
    {
        EventSystem.GetInstance().TriggerEvent(EEvents.ON_LEVEL_END, null);
        EventSystem.GetInstance().TriggerEvent(EEvents.ON_SAVING_SCORE, null);
        EventSystem.GetInstance().TriggerEvent(EEvents.ON_FINAL_SCORE, null);
        EventSystem.GetInstance().TriggerEvent(EEvents.ON_DEMO_END, null);
    }
}
