using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Dialogue : MonoBehaviour
{
    [SerializeField] private DialogueScriptable data;
    [SerializeField] private TextMeshProUGUI dialogueText;
    [SerializeField] private int dialogueIndex;
    [SerializeField] private float dialogueTimer;
    [SerializeField] private GameObject dialogueScreen;
    private bool isAudioPlaying;

    private void OnEnable()
    {
        isAudioPlaying = false;
        StartCoroutine(TypewriterRoutine());
        StartCoroutine(CloseDialogueTimer());
    }

    private void Update()
    {
        if (!isAudioPlaying)
        {
            StartCoroutine(DialogueSound());
            isAudioPlaying = true;
        }
    }
    private IEnumerator DialogueSound()
    {
        if (AudioSystem.GetInstance() != null)
        {
            for (int i = 0; i < 4; i++)
            {
                AudioSystem.GetInstance().PlaySound(ESound.DIALOGUE_BOX, transform.position, 1f);
                yield return new WaitForSeconds(0.15f);
            }
        }
    }

    private IEnumerator CloseDialogueTimer()
    {

        yield return new WaitForSeconds(dialogueTimer);
        dialogueIndex++;
        gameObject.SetActive(false);
    }

    private IEnumerator TypewriterRoutine()
    {
        dialogueText.text = "";
        yield return new WaitForSeconds(0.25f);

        for (int i = 0; i < data.Descriptions[dialogueIndex].Dialogue.Length; i++)
        {
            dialogueText.text += data.Descriptions[dialogueIndex].Dialogue[i];

            yield return new WaitForSeconds(0.05f);
        }
    }
}
