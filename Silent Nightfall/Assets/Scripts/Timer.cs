using UnityEngine;
using UnityEngine.UI;

public class Timer : MonoBehaviour
{
    public static Timer instance;


    public Text timerText;

    private float timer = 0f;
    private bool timerRunning = false;

    void Awake()
    {
        instance = this;
    }

    void Update()
    {
        if (timerRunning)
        {
            timer += Time.deltaTime;
            if (timerText != null)
                timerText.text = "Time: " + timer.ToString("F2");
        }
    }

    public void StartTimer()
    {
        timer = 0f;
        timerRunning = true;
        if (timerText != null)
            timerText.text = "Time: 0.00";
        Debug.Log("Timer started!");
    }

    public void StopAndResetTimer()
    {
        timerRunning = false;
        timer = 0f;
        if (timerText != null)
            timerText.text = "Time: 0.00";
        Debug.Log("Timer stopped and reset!");
    }

    public void StopTimer()
    {
        timerRunning = false;
        Debug.Log("Timer stopped at: " + timer.ToString("F2"));
    }

    public float GetTime()
    {
        return timer;
    }
}