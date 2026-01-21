using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class StartScreen : MonoBehaviour
{
    [SerializeField] private GameObject fadeObject;
    [SerializeField] private Image fadeImage;
    [SerializeField] private GameObject pressKey;
    [SerializeField] private GameObject panelObject;
    [SerializeField] CanvasGroup titleCanvas;
    [SerializeField] private int sceneToLoad;
    [SerializeField] private AudioSource buttonAudio;
    [SerializeField] private GameObject musicFadeSource;
    [SerializeField] private float soundFadeDelay;
    private AudioSource fadeSourceVolume;
    private float musicFadeTimer = 0;
    private bool spaceIsPressed;
    void Start()
    {
        Time.timeScale = 1;
        if(titleCanvas != null)
        {
            StartCoroutine(TitleLerp());
        }
        if (musicFadeSource != null)
        {
            fadeSourceVolume = musicFadeSource.GetComponent<AudioSource>();
        }
        Cursor.visible = true;
    }
    private void Update()
    {

        if (!spaceIsPressed && Input.GetKeyDown(KeyCode.Space))
        {
            StartCoroutine(AudioFadeOutLerp());
            StartCoroutine(PressSpace());
            spaceIsPressed = true;
        }
    }

    private IEnumerator PressSpace()
    {

        if (AudioSystem.GetInstance() != null)
        {
            AudioSystem.GetInstance().PlaySound(ESound.BUTTON_CONFIRMATION, transform.position);
        }
        else
        {
            buttonAudio.Play();
        }
        
        fadeObject.SetActive(true);
        if (panelObject != null)
        {
            panelObject.SetActive(true);
        }
        StartCoroutine(TextFlash());
        StartCoroutine(FadeOutLerp(1, 2));
        yield return new WaitForSeconds(4);
        SceneManager.LoadScene(sceneToLoad);
    }

    private IEnumerator FadeOutLerp(float endValue, float duration)
    {

        float elapsed = 0;
        float startValue = fadeImage.color.a;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float newAlpha = Mathf.Lerp(startValue, endValue, elapsed / duration);
            fadeImage.color = new Color(fadeImage.color.r, fadeImage.color.g, fadeImage.color.b, newAlpha);
            yield return null;
        }
    }

    private IEnumerator TitleLerp()
    {
        float elapsed = 0;
        float duration = 2f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            titleCanvas.alpha = Mathf.Lerp(0, 1, elapsed / duration);
            yield return null;
        }
        titleCanvas.alpha = 1;
    }

    private IEnumerator TextFlash()
    {
        for (int i = 0; i < 30; i++)
        {
            pressKey.SetActive(false);
            yield return new WaitForSeconds(0.1F);
            pressKey.SetActive(true);
            yield return new WaitForSeconds(0.1F);
        }
    }

    public void OnStage1Clicked()
    {
        buttonAudio.Play();
        fadeObject.SetActive(true);
        StartCoroutine(AudioFadeOutLerp());
        StartCoroutine(StageLoadDelay(3));
    }

    public void OnStage2Clicked()
    {
        buttonAudio.Play();
        fadeObject.SetActive(true);
        StartCoroutine(AudioFadeOutLerp());
        StartCoroutine(StageLoadDelay(4));
    }

    public void OnBossStageClicked()
    {
        buttonAudio.Play();
        fadeObject.SetActive(true);
        StartCoroutine(AudioFadeOutLerp());
        StartCoroutine(StageLoadDelay(5));
    }

    private IEnumerator StageLoadDelay(int index)
    {
        yield return StartCoroutine(FadeOutLerp(1, 2));
        yield return new WaitForSeconds(0.5f);
        SceneManager.LoadScene(index);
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