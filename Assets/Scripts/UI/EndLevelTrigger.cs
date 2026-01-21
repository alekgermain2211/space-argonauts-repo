using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EndLevelTrigger : MonoBehaviour
{
    [SerializeField] private float loadSceneTimer;
    [SerializeField] private int sceneToLoad;
    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "Player")
        {
            EventSystem.GetInstance().TriggerEvent(EEvents.ON_DISABLING_COLLIDER, null);
            EventSystem.GetInstance().TriggerEvent(EEvents.ON_LEVEL_END, null);
            EventSystem.GetInstance().TriggerEvent(EEvents.ON_SHOW_END_TEXT, null);
            EventSystem.GetInstance().TriggerEvent(EEvents.ON_SAVING_SCORE, null);
            AudioSystem.GetInstance().PlaySound(ESound.LEVEL_COMPLETE, transform.position);
            
            StartCoroutine(SwitchToLevelTwo());
        }
    }
    private IEnumerator SwitchToLevelTwo()
    {
        yield return new WaitForSeconds(loadSceneTimer);
        SceneManager.LoadScene(sceneToLoad);
    }
}
