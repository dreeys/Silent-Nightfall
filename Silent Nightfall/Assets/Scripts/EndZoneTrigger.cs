using UnityEngine;

/// <summary>
/// Detects when the player enters the end zone and handles timer and leaderboard logic.
/// </summary>
public class EndZoneTrigger : MonoBehaviour
{
    /// <summary>
    /// Called when another collider enters this trigger collider.
    /// Checks if the player has finished and records their time.
    /// </summary>
    /// <param name="other">The collider that entered the trigger.</param>
    private void OnTriggerEnter(Collider other)
    {
        // Check if the collider belongs to the player
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player entered EndZone!");

            // Ensure the Timer singleton exists
            if (Timer.instance != null)
            {
                // Stop the timer and get the final time
                Timer.instance.StopTimer();
                float finishedTime = Timer.instance.GetTime();

                // Ensure the Leaderboard singleton exists
                if (Leaderboard.instance != null)
                {
                    // Save the player's finished time to the leaderboard
                    Leaderboard.instance.SaveTime(finishedTime);
                }
                else
                {
                    Debug.LogWarning("Leaderboard.instance is null!");
                }
            }
            else
            {
                Debug.LogWarning("Timer.instance is null!");
            }
        }
    }
}