using UnityEngine;

public class ParallaxController : MonoBehaviour
{
    // Drag your Player object here
    [SerializeField] private Transform playerTransform;

    // Time it takes for the background to catch up.
    // Smaller number = faster/sharper follow.
    // Bigger number = slower/smoother follow.
    [SerializeField] private float smoothTime = 0.5f;

    // This is used by the function to track current speed, no need to touch it.
    private Vector3 velocity = Vector3.zero;

    void LateUpdate()
    {
        if (playerTransform == null)
        {
            return; // Don't do anything if the player isn't assigned
        }

        // Find the target position: player's X, but our own Y and Z.
        Vector3 targetPosition = new Vector3(playerTransform.position.x, transform.position.y, transform.position.z);

        // Smoothly move from our current position to the target position over time.
        transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref velocity, smoothTime);
    }
}