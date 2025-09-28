using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    public PlayerMovement movement;
    public Transform respawnPoint;
    public Timer timer;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("STARTZONE"))
        {
            if (timer != null)
                timer.StopAndResetTimer();
            Debug.Log("Player entered start zone, timer stopped and reset!");
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("STARTZONE"))
        {
            if (timer != null)
                timer.StartTimer();
            Debug.Log("Player exited start zone, timer started!");
        }
    }

    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.collider.CompareTag("Obstacle"))
        {
            if (timer != null)
                timer.StopAndResetTimer();
            Debug.Log("Player hit an obstacle, timer stopped and reset!");

            if (movement != null && respawnPoint != null)
            {
                movement.enabled = false;
                transform.position = respawnPoint.position;
                movement.enabled = true;
            }
        }
    }
}