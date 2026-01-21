using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BossLevelLoad : MonoBehaviour
{
    [SerializeField] private float loadSceneTimer;
    [SerializeField] private int sceneToLoad;
    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "Player")
        {
            StartCoroutine(SwitchToLevelTwo());
            EventSystem.GetInstance().TriggerEvent(EEvents.ON_SAVING_SCORE, null);
            EventSystem.GetInstance().TriggerEvent(EEvents.ON_DISABLING_COLLIDER, null);
        }
    }
    private IEnumerator SwitchToLevelTwo()
    {
        yield return new WaitForSeconds(loadSceneTimer);
        SceneManager.LoadScene(sceneToLoad);
    }
}
