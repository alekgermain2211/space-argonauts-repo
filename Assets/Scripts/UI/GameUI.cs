using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;

public class GameUI : MonoBehaviour
{
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] TextMeshProUGUI scoreGUI;
    [SerializeField] TextMeshProUGUI endScoreGUI;
    [SerializeField] private GameObject scoreAdded;
    [SerializeField] private List<Image> healthIcons = new List<Image>();
    [SerializeField] private GameObject[] bombsInUI;
    [SerializeField] private GameObject goodLuckText;
    [SerializeField] private GameObject goodJobText;
    [SerializeField] private GameObject gameControls;
    [SerializeField] private GameObject gameOverScreen;
    [SerializeField] GameObject pausePanel;
    [SerializeField] private Slider bossSlider;

    private int scoreToIncrement;
    private int iconCount;
    private int bombCount;
    private int savedScore;
    private int finalScore;
    private bool gameIsPaused;

    void Start()
    {
        iconCount = 6;
        canvasGroup = GetComponent<CanvasGroup>();
        GolemBehaviour golem = FindObjectOfType<GolemBehaviour>();
        if (golem != null)
        {
            golem.OnHealthChanged += UpdateGolemHealthValue;
        }

        EventManager eventManager = FindObjectOfType<EventManager>();
        eventManager.onPointsChanged += UpdateScoreValue;
        eventManager.onAddedPoints += DisplayAddedScore;

        StartCoroutine(DisableGoodLuckText());

        EventSystem.GetInstance().SubscribeTo(EEvents.ON_DECREASED_HEALTH, OnDecreasedHealth);
        EventSystem.GetInstance().SubscribeTo(EEvents.ON_BOMB_ADDED_TO_INVENTORY, AddBombsInUI);
        EventSystem.GetInstance().SubscribeTo(EEvents.ON_BOMB_REMOVED_FROM_INVENTORY, RemoveBombsInUI);
        EventSystem.GetInstance().SubscribeTo(EEvents.ON_DEATH, OnDeath);
        EventSystem.GetInstance().SubscribeTo(EEvents.ON_SHOW_END_TEXT, LevelEndUI);
        EventSystem.GetInstance().SubscribeTo(EEvents.ON_CUTSCENE_START, UIOpacity);
        EventSystem.GetInstance().SubscribeTo(EEvents.ON_SAVING_SCORE, SaveScore);
        EventSystem.GetInstance().SubscribeTo(EEvents.ON_LOADING_SCORE, LoadScore);
        EventSystem.GetInstance().SubscribeTo(EEvents.ON_FINAL_SCORE, FinalScore);
        EventSystem.GetInstance().SubscribeTo(EEvents.ON_RETRY_LEVEL, OnRetryLevel);
    }
    private void OnDestroy()
    {
        EventSystem.GetInstance().UnsubscribeTo(EEvents.ON_DECREASED_HEALTH, OnDecreasedHealth);
        EventSystem.GetInstance().UnsubscribeTo(EEvents.ON_BOMB_ADDED_TO_INVENTORY, AddBombsInUI);
        EventSystem.GetInstance().UnsubscribeTo(EEvents.ON_BOMB_REMOVED_FROM_INVENTORY, RemoveBombsInUI);
        EventSystem.GetInstance().UnsubscribeTo(EEvents.ON_DEATH, OnDeath);
        EventSystem.GetInstance().UnsubscribeTo(EEvents.ON_SHOW_END_TEXT, LevelEndUI);
        EventSystem.GetInstance().UnsubscribeTo(EEvents.ON_CUTSCENE_START, UIOpacity);
        EventSystem.GetInstance().UnsubscribeTo(EEvents.ON_SAVING_SCORE, SaveScore);
        EventSystem.GetInstance().UnsubscribeTo(EEvents.ON_LOADING_SCORE, LoadScore);
        EventSystem.GetInstance().UnsubscribeTo(EEvents.ON_FINAL_SCORE, FinalScore);
        EventSystem.GetInstance().UnsubscribeTo(EEvents.ON_RETRY_LEVEL, OnRetryLevel);
    }

    private void Update()
    {
        Cursor.visible = false;
        PauseGame();
    }

    private void PauseGame()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            gameIsPaused = !gameIsPaused;
            pausePanel.SetActive(gameIsPaused);
        }
        if (!gameIsPaused)
        {
            Time.timeScale = 1;
            Cursor.visible = false;
        }
        if (gameIsPaused)
        {
            Time.timeScale = 0;
            Cursor.visible = true;
        }

    }

    private void UpdateGolemHealthValue(int newValue)
    {
        bossSlider.value = newValue;
    }
    private void OnDecreasedHealth(Dictionary<string, object> newValue)
    {
        StartCoroutine(DecreaseHealthAnimation());
    }
    private IEnumerator DecreaseHealthAnimation()
    {
        if (iconCount >= 1)
        {
            healthIcons[iconCount - 1].transform.Translate(Vector3.down * 400 * Time.deltaTime);
            for (int i = 0; i < 5; i++)
            {
                healthIcons[iconCount - 1].enabled = false;
                yield return new WaitForSeconds(0.1f);
                healthIcons[iconCount - 1].enabled = true;
                yield return new WaitForSeconds(0.1f);
            }
            GameObject.Destroy(healthIcons[iconCount - 1]);
            healthIcons.RemoveAt(iconCount - 1);
            iconCount--;
        }
    }
    private void UpdateScoreValue(int totalScore)
    {

        StartCoroutine(IncrementScore(totalScore));
        endScoreGUI.text = totalScore.ToString();
        savedScore = totalScore;

    }

    private IEnumerator IncrementScore(int totalScore)
    {
        AudioSystem.GetInstance().PlaySound(ESound.SCORE_UP, transform.position);
        while (scoreToIncrement < totalScore)
        {
            if (totalScore == 9999)
            {
                scoreToIncrement += 1111;
            }
            else
            {
                scoreToIncrement += 50;
            }
            scoreGUI.text = scoreToIncrement.ToString();
            yield return new WaitForSeconds(0.1f);
        }
    }

    private void SaveScore(Dictionary<string, object> newValue)
    {
        SaveSystem.Save(savedScore);
    }

    private void LoadScore(Dictionary<string, object> newValue)
    {
        SaveData loadData = SaveSystem.Load();

        savedScore = loadData.playerScore;
        scoreGUI.text = savedScore.ToString();
    }

    private void FinalScore(Dictionary<string, object> newValue)
    {
        finalScore = savedScore;
    }

    private void DisplayAddedScore(int pointsToAdd)
    {
        if (gameObject != null)
        {
            StartCoroutine(AnimateAddedScore(pointsToAdd));
        }
    }
    public IEnumerator AnimateAddedScore(int points)
    {
        scoreAdded.GetComponent<RectTransform>().anchoredPosition = new Vector2(800, 250);
        scoreAdded.GetComponent<TextMeshProUGUI>().text = "+ " + points;
        for (int i = 0; i < 5; i++)
        {
            scoreAdded.transform.Translate(Vector3.up * 7);
            yield return new WaitForSeconds(0.1F);
            scoreAdded.SetActive(true);
            yield return new WaitForSeconds(0.1F);
            scoreAdded.SetActive(false);
        }
    }

    private void OnRetryLevel(Dictionary<string, object> newValue)
    {
        SaveData loadData = SaveSystem.Load();

        savedScore = loadData.playerScore;
        if (savedScore >= 5000)
        {
            savedScore -= 5000;
        }
        else if (savedScore < 5000)
        {
            savedScore = 0;
        }
        SaveSystem.Save(savedScore);
    }
    private void AddBombsInUI(Dictionary<string, object> newValue)
    {
        bombCount++;
        bombsInUI[bombCount - 1].SetActive(true);
    }
    private void RemoveBombsInUI(Dictionary<string, object> newValue)
    {
        bombsInUI[bombCount - 1].SetActive(false);
        bombCount--;
    }
    private void OnDeath(Dictionary<string, object> newValue)
    {
        gameOverScreen.SetActive(true);
        gameObject.SetActive(false);
    }

    private IEnumerator DisableGoodLuckText()
    {
        yield return new WaitForSeconds(1f);
        goodLuckText.SetActive(false);
    }

    private void LevelEndUI(Dictionary<string, object> newValue)
    {
        goodJobText.SetActive(true);
    }

    private void UIOpacity(Dictionary<string, object> newValue)
    {
        canvasGroup.alpha = 0;
    }

    public void OnQuitButton()
    {
       Application.Quit();
    }

    public void OnBackToStartButton()
    {
        SceneManager.LoadScene(0);
    }
}
