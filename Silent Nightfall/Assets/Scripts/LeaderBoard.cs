using System.Collections.Generic;
using UnityEngine;

public class Leaderboard : MonoBehaviour
{
    public static Leaderboard instance;

    private List<float> topTimes = new List<float>();

    void Awake()
    {
        instance = this;
        LoadTimes();
    }

    public void SaveTime(float time)
    {
        topTimes.Add(time);
        topTimes.Sort();
        if (topTimes.Count > 10) topTimes.RemoveAt(10);

        SaveToPrefs();

        Debug.Log("Time saved to leaderboard: " + time.ToString("F2"));
    }

    void SaveToPrefs()
    {
        for (int i = 0; i < topTimes.Count; i++)
        {
            PlayerPrefs.SetFloat("Time" + i, topTimes[i]);
        }
    }

    void LoadTimes()
    {
        topTimes.Clear();
        for (int i = 0; i < 10; i++)
        {
            if (PlayerPrefs.HasKey("Time" + i))
                topTimes.Add(PlayerPrefs.GetFloat("Time" + i));
        }
    }

    public List<float> GetTopTimes()
    {
        return new List<float>(topTimes);
    }
}
