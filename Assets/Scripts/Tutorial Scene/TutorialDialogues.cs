using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialDialogues : MonoBehaviour
{
    [SerializeField] private GameObject spinDialogue;
    [SerializeField] private GameObject ringDialogue;
    [SerializeField] private GameObject bombDialogue;
    void Start()
    {
        StartCoroutine(DialogueObjectsTimer());
    }

    private IEnumerator DialogueObjectsTimer()
    {
        spinDialogue.SetActive(true);
        yield return new WaitForSeconds(4.5f);
        ringDialogue.SetActive(true);
        yield return new WaitForSeconds(4f);
        bombDialogue.SetActive(true);
    }
}
