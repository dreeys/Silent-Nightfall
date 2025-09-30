using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Simple timer component for tracking elapsed time in seconds.
/// Displays the timer on a UI Text element and provides control methods.
/// </summary>
public class Timer : MonoBehaviour
{
    // Singleton instance for global access to the timer
    public static Timer instance;

    // Reference to the UI Text element that displays the timer
    public Text timerText;

    // The current elapsed time in seconds
    private float timer = 0f;

    // Indicates whether the timer is currently running
    private bool timerRunning = false;

    /// <summary>
    /// Unity event called when the script instance is loaded.
    /// Sets up the singleton instance.
    /// </summary>
    void Awake()
    {
        instance = this;
    }

    /// <summary>
    /// Unity event called once per frame.
    /// Updates the timer if it is running and refreshes the UI display.
    /// </summary>
    void Update()
    {
        if (timerRunning)
        {
            // Increment timer by the time since last frame
            timer += Time.deltaTime;

            // Update the UI text if assigned
            if (timerText != null)
                timerText.text = "Time: " + timer.ToString("F2");
        }
    }

    /// <summary>
    /// Starts the timer and resets the elapsed time to zero.
    /// Updates the UI display and logs the event.
    /// </summary>
    public void StartTimer()
    {
        timer = 0f;
        timerRunning = true;

        if (timerText != null)
            timerText.text = "Time: 0.00";

        Debug.Log("Timer started!");
    }

    /// <summary>
    /// Stops the timer and resets the elapsed time to zero.
    /// Updates the UI display and logs the event.
    /// </summary>
    public void StopAndResetTimer()
    {
        timerRunning = false;
        timer = 0f;

        if (timerText != null)
            timerText.text = "Time: 0.00";

        Debug.Log("Timer stopped and reset!");
    }

    /// <summary>
    /// Stops the timer but does not reset the elapsed time.
    /// Logs the current time.
    /// </summary>
    public void StopTimer()
    {
        timerRunning = false;
        Debug.Log("Timer stopped at: " + timer.ToString("F2"));
    }

    /// <summary>
    /// Returns the current elapsed time in seconds.
    /// </summary>
    /// <returns>Elapsed time as a float.</returns>
    public float GetTime()
    {
        return timer;
    }
}