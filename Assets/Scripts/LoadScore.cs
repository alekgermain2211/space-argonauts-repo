using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoadScore : MonoBehaviour
{
    void Start()
    {
        StartCoroutine(LoadScoreRoutine());
    }

    private IEnumerator LoadScoreRoutine()
    {
        yield return new WaitForSeconds(0.1f);
        EventSystem.GetInstance().TriggerEvent(EEvents.ON_LOADING_SCORE, null);
    }
}
