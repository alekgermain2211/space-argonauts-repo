using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using static UnityEngine.EventSystems.EventTrigger;

public class ScoreUI : MonoBehaviour
{
    [SerializeField] private GameObject inputObject;
    [SerializeField] private GameObject scoreEntryPrefab;
    [SerializeField] private Transform content;
    [SerializeField] private GameObject replay;
    private bool nameHasBeenInputted;

    private InputField inputField;

    private GameObject scoreEntry;

    private int finalScore;
    void Start()
    {
        InstantiateScoreEntryPrefab();
        inputField = inputObject.GetComponent<InputField>();
        Cursor.visible = true;
        SaveData loadData = SaveSystem.Load();
        finalScore = loadData.playerScore;

        if (scoreEntry != null)
        {
            scoreEntry.transform.Find("Score").GetComponentInChildren<TextMeshProUGUI>().text = finalScore.ToString();
        }
    }

    void Update()
    {
        if (!nameHasBeenInputted)
        {
            scoreEntry.transform.Find("Name").GetComponentInChildren<TextMeshProUGUI>().text = " ";

        }
        if (Input.GetKeyDown(KeyCode.Return))
        {
            nameHasBeenInputted = true;
            if (scoreEntry != null)
            {
                scoreEntry.transform.Find("Name").GetComponentInChildren<TextMeshProUGUI>().text = inputField.inputtedName;
            }
            inputObject.SetActive(false);

            string playerName = inputField.inputtedName;
            int score = SaveSystem.Load().playerScore;
            SaveSystem.SaveEntry(playerName, score);

            replay.SetActive(true);
            InstantiateScoreEntryPrefab();
        }
    }

    private void InstantiateScoreEntryPrefab()
    {
        LeaderboardListData data = SaveSystem.LoadLeaderboard();
        foreach (Transform child in content)
        {
            Destroy(child.gameObject);
        }

        if (data.leaderboard.Count == 0)
        {
            scoreEntry = Instantiate(scoreEntryPrefab, content);
        }
        else
        {
            foreach (var entry in data.leaderboard)
            {
                scoreEntry = Instantiate(scoreEntryPrefab, content);
                scoreEntry.transform.Find("Name").GetComponentInChildren<TextMeshProUGUI>().text = entry.playerName;
                scoreEntry.transform.Find("Score").GetComponentInChildren<TextMeshProUGUI>().text = entry.playerScore.ToString();
            }
        }
    }
}
