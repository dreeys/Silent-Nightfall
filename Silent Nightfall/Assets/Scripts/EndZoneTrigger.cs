using UnityEngine;

public class EndZoneTrigger : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player entered EndZone!");

            if (Timer.instance != null)
            {
                Timer.instance.StopTimer();
                float finishedTime = Timer.instance.GetTime();

                if (Leaderboard.instance != null)
                {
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