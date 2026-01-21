using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[System.Serializable]
public class SaveData
{
    public int playerScore;

    public SaveData(int score)
    {
        playerScore = score;
    }
}

[System.Serializable]
public class LeaderboardEntryData
{
    public int playerScore;
    public string playerName;


    public LeaderboardEntryData(string name, int score)
    {
        playerScore = score;
        playerName = name;
    }
}

[System.Serializable]
public class LeaderboardListData
{
    public List<LeaderboardEntryData> leaderboard = new List<LeaderboardEntryData>();
}

public class SaveSystem : MonoBehaviour
{
    private static string scorePath => Application.persistentDataPath + "/SaveGame.json";
    private static string leaderboardPath => Application.persistentDataPath + "/Leaderboard.json";

    public static void Save(int score)
    {
        SaveData data = new SaveData(score);
        string json = JsonUtility.ToJson(data);
        File.WriteAllText(scorePath, json);
    }

    public static SaveData Load()
    {
        if (File.Exists(scorePath))
        {
            string json = File.ReadAllText(scorePath);
            return JsonUtility.FromJson<SaveData>(json);
        }
        return new SaveData(0);
    }

    public static void SaveEntry(string name, int score)
    {
        LeaderboardListData data = LoadLeaderboard();
        data.leaderboard.Add(new LeaderboardEntryData(name, score));

        data.leaderboard.Sort((a, b) => b.playerScore.CompareTo(a.playerScore));

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(leaderboardPath, json);
    }

    public static LeaderboardListData LoadLeaderboard()
    {
        if (File.Exists(leaderboardPath))
        {
            string json = File.ReadAllText(leaderboardPath);
            return JsonUtility.FromJson<LeaderboardListData>(json);
        }
        return new LeaderboardListData();
    }
}
