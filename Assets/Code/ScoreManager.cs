using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class ScoreEntry
{
    public int Seconds;
    public int Suspicion;
    public int ItemsTaken;

    public int TimePoints => Mathf.Max(0, 1000 - Seconds * 2);
    public int SuspicionPoints => (100 - Suspicion) * 5;
    public int ItemPoints => (ScoreManager.MaxItems - ItemsTaken) * 50;
    public int Total => TimePoints + SuspicionPoints + ItemPoints;
}

[Serializable]
public class ScoreList
{
    public List<ScoreEntry> Entries = new List<ScoreEntry>();
}

public static class ScoreManager
{
    public const int MaxItems = 10;
    private const int MaxResults = 10;
    private const string SaveKey = "BestScores";

    public static int ItemsTaken => Loadout.Total;
    public static ScoreEntry Last { get; private set; }

    public static void AddResult(float seconds, float suspicion)
    {
        Last = new ScoreEntry
        {
            Seconds = Mathf.FloorToInt(seconds),
            Suspicion = Mathf.RoundToInt(suspicion),
            ItemsTaken = ItemsTaken
        };

        ScoreList list = Load();
        list.Entries.Add(Last);
        list.Entries.Sort((a, b) => b.Total.CompareTo(a.Total));
        if (list.Entries.Count > MaxResults)
            list.Entries.RemoveAt(list.Entries.Count - 1);

        PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(list));
        PlayerPrefs.Save();
    }

    public static ScoreList Load()
    {
        string json = PlayerPrefs.GetString(SaveKey, "");
        return json == "" ? new ScoreList() : JsonUtility.FromJson<ScoreList>(json);
    }
}
