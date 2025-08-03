using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    // You can set the name of your first level here in the Inspector
    [SerializeField] private string level1SceneName = "Level";

    public void PlayGame()
    {
        // Loads the first level
        SceneManager.LoadScene(level1SceneName);
    }

    public void GoToCredits()
    {
        // Loads the "Credits" scene
        SceneManager.LoadScene("Credits");
    }

    public void GoToLevel1()
    {
        // Loads the "MainMenu" scene (for a back button in the credits)
        SceneManager.LoadScene("Level 1");
    }
    public void GoToLevel2()
    {
        // Loads the "MainMenu" scene (for a back button in the credits)
        SceneManager.LoadScene("Level 2");
    }


   public void GoToLevel3()
    {
        // Loads the "MainMenu" scene (for a back button in the credits)
        SceneManager.LoadScene("Level 3");
    }


    public void GoToMainMenu()
    {
        // Loads the "MainMenu" scene (for a back button in the credits)
        SceneManager.LoadScene("MainMenu");
    }



    public void QuitGame()
    {
        // Quits the application
        Debug.Log("Quitting Game..."); // This message shows in the editor
        Application.Quit();
    }
}