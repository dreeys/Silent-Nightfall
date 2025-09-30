using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Manages the leaderboard for top player times.
/// Handles saving, loading, and retrieving the best times.
/// </summary>
public class Leaderboard : MonoBehaviour
{
    // Singleton instance for global access to the leaderboard
    public static Leaderboard instance;

    // List storing the top times (best times) as floats
    private List<float> topTimes = new List<float>();

    /// <summary>
    /// Unity event called when the script instance is being loaded.
    /// Initializes the singleton and loads saved times.
    /// </summary>
    void Awake()
    {
        instance = this; // Set the singleton instance
        LoadTimes();     // Load previously saved times from PlayerPrefs
    }

    /// <summary>
    /// Adds a new time to the leaderboard, sorts the list,
    /// keeps only the top 10 times, and saves them.
    /// </summary>
    /// <param name="time">The time to add to the leaderboard.</param>
    public void SaveTime(float time)
    {
        topTimes.Add(time);    // Add the new time
        topTimes.Sort();       // Sort times in ascending order (best times first)
        if (topTimes.Count > 10) topTimes.RemoveAt(10); // Keep only top 10

        SaveToPrefs(); // Save updated times to PlayerPrefs

        Debug.Log("Time saved to leaderboard: " + time.ToString("F2"));
    }

    /// <summary>
    /// Saves the current top times to PlayerPrefs for persistence.
    /// Each time is saved with a unique key ("Time0", "Time1", ...).
    /// </summary>
    void SaveToPrefs()
    {
        for (int i = 0; i < topTimes.Count; i++)
        {
            PlayerPrefs.SetFloat("Time" + i, topTimes[i]);
        }
    }

    /// <summary>
    /// Loads up to 10 saved times from PlayerPrefs into the leaderboard.
    /// Clears the current list before loading.
    /// </summary>
    void LoadTimes()
    {
        topTimes.Clear(); // Remove any existing times
        for (int i = 0; i < 10; i++)
        {
            // Check if a saved time exists for this index
            if (PlayerPrefs.HasKey("Time" + i))
                topTimes.Add(PlayerPrefs.GetFloat("Time" + i));
        }
    }

    /// <summary>
    /// Returns a copy of the current top times list.
    /// </summary>
    /// <returns>List of top times (float values).</returns>
    public List<float> GetTopTimes()
    {
        // Return a new list to prevent external modification of the internal list
        return new List<float>(topTimes);
    }
}