using UnityEngine;
using UnityEngine.SceneManagement;

public class Hurdle : MonoBehaviour
{
    // This function is called when another collider touches this object's collider.
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Check if the object we collided with has the "Player" tag.
        if (collision.gameObject.CompareTag("Player"))
        {
            // If it's the player, get the index of the current scene and reload it.
            AudioManager.Instance.PlaySfx(AudioManager.Instance.playerDeathSfx);
            int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
            SceneManager.LoadScene(currentSceneIndex);
        }
    }
}