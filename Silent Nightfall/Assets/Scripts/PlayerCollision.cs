using UnityEngine;

/// <summary>
/// Handles player collision events, including interactions with start zones and obstacles.
/// Manages timer control and player respawn logic.
/// </summary>
public class PlayerCollision : MonoBehaviour
{
    // Reference to the PlayerMovement script to enable/disable movement and respawn the player
    public PlayerMovement movement;

    // The position where the player will respawn after hitting an obstacle
    public Transform respawnPoint;

    // Reference to the Timer script to control timing based on player actions
    public Timer timer;

    /// <summary>
    /// Called when the player's collider enters a trigger collider.
    /// Used to detect entry into the start zone.
    /// </summary>
    /// <param name="other">The collider the player entered.</param>
    void OnTriggerEnter(Collider other)
    {
        // Check if the player entered the start zone
        if (other.CompareTag("STARTZONE"))
        {
            // Stop and reset the timer if it exists
            if (timer != null)
                timer.StopAndResetTimer();

            Debug.Log("Player entered start zone, timer stopped and reset!");
        }
    }

    /// <summary>
    /// Called when the player's collider exits a trigger collider.
    /// Used to detect exit from the start zone.
    /// </summary>
    /// <param name="other">The collider the player exited.</param>
    void OnTriggerExit(Collider other)
    {
        // Check if the player exited the start zone
        if (other.CompareTag("STARTZONE"))
        {
            // Start the timer if it exists
            if (timer != null)
                timer.StartTimer();

            Debug.Log("Player exited start zone, timer started!");
        }
    }

    /// <summary>
    /// Called when the player's character controller hits a collider.
    /// Used to detect collisions with obstacles.
    /// </summary>
    /// <param name="hit">Information about the collision.</param>
    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        // Check if the player hit an obstacle
        if (hit.collider.CompareTag("Obstacle"))
        {
            // Stop and reset the timer if it exists
            if (timer != null)
                timer.StopAndResetTimer();

            Debug.Log("Player hit an obstacle, timer stopped and reset!");

            // Respawn the player at the respawn point if references are set
            if (movement != null && respawnPoint != null)
            {
                movement.enabled = false; // Disable movement to avoid conflicts during teleport
                transform.position = respawnPoint.position; // Move player to respawn point
                movement.enabled = true; // Re-enable movement
            }
        }
    }
}