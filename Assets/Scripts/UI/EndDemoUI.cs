using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class EndDemoUI : MonoBehaviour
{
    [SerializeField] private Image fadeObject;
    [SerializeField] private GameObject pressKey;
    [SerializeField] private GameObject musicFadeSource;
    [SerializeField] private float soundFadeDelay;
    private AudioSource fadeSourceVolume;
    private float musicFadeTimer = 0;

    private void Start()
    {
        if (musicFadeSource != null)
        {
            fadeSourceVolume = musicFadeSource.GetComponent<AudioSource>();
        }
    }
    void Update()
    {
        StartCoroutine(PressSpace());
    }

    private IEnumerator PressSpace()
    {

        if (Input.GetKeyDown(KeyCode.Space))
        {
            StartCoroutine(AudioFadeOutLerp());
            StartCoroutine(TextFlash());
            StartCoroutine(FadeOutLerp(1, 2));
            yield return new WaitForSeconds(4);
            SceneManager.LoadScene(6);
        }
    }

    private IEnumerator FadeOutLerp(float endValue, float duration)
    {
        float elapsed = 0;
        float startValue = fadeObject.color.a;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float newAlpha = Mathf.Lerp(startValue, endValue, elapsed / duration);
            fadeObject.color = new Color(fadeObject.color.r, fadeObject.color.g, fadeObject.color.b, newAlpha);
            yield return null;
        }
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
