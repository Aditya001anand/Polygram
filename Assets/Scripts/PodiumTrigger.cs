using UnityEngine;

public class PodiumTrigger : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        // When the player enters the trigger, tell the LevelManager
        if (other.CompareTag("Player"))
        {
            LevelManager.Instance.OnPodiumTriggered();
        }
    }
}