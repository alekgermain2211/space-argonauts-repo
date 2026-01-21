using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelStartUI : MonoBehaviour
{
    [SerializeField] private List<GameObject> countDown;
    [SerializeField] private Image fadeObject;
    [SerializeField] private int sceneToLoad;
    [SerializeField] private AudioSource engineStart;

    void Start()
    {
        StartCoroutine(CountDown());
        Cursor.visible = false;
    }
    private IEnumerator CountDown()
    {
        yield return new WaitForSeconds(3f);
        
        countDown[0].SetActive(true); 
        yield return new WaitForSeconds(1.6f);
        engineStart.Play();
        countDown[0].SetActive(false);
        countDown[1].SetActive(true);
        yield return new WaitForSeconds(1.1f);
        countDown[1].SetActive(false);
        countDown[2].SetActive(true);
        yield return new WaitForSeconds(0.7f);
        countDown[2].SetActive(false);
        countDown[3].SetActive(true);
        yield return new WaitForSeconds(0.5f);
        countDown[4].SetActive(true);
        StartCoroutine(FadeOut(1, 1));
        yield return new WaitForSeconds(5f);
        SceneManager.LoadScene(sceneToLoad);
    }

    private IEnumerator FadeOut(float endValue, float duration)
    {
        yield return new WaitForSeconds(2);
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
}
