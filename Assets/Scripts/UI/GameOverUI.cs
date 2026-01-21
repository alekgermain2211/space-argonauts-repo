using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private int currentSceneIndex;

    public void Start()
    {
        Cursor.visible = true;
    }

    public void OnQuitButton()
    {
        Application.Quit();
    }

    public void OnBackToStartButton()
    {
        SceneManager.LoadScene(0);
    }

    public void OnRetryButton()
    {
        EventSystem.GetInstance().TriggerEvent(EEvents.ON_RETRY_LEVEL, null);
        SceneManager.LoadScene(currentSceneIndex);
    }
}
