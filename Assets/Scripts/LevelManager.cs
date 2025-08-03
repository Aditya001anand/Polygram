using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro; // Needed for the result text

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }

    [Header("Level Data")]
    public string wordToGuess;

    [Header("UI References")]
    [SerializeField] private GameObject collectBubblesMessageUI;
    [SerializeField] private SimplePuzzle puzzleUI;

    [Header("Result Settings")]
    [SerializeField] private TextMeshProUGUI resultTextUI; // The text that shows the result
    [SerializeField] private string mainMenuSceneName = "MainMenu"; // Name of your Main Menu scene
    [SerializeField] private float resultDisplayTime = 3f; // How long to show the message

    private int totalBubblesInLevel;
    private int bubblesCollected;
    private List<char> collectedLetters = new List<char>();

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); }
        else { Instance = this; }
    }

    public void SetLevelWord(string word)
    {
        wordToGuess = word;
        totalBubblesInLevel = word.Length;
        bubblesCollected = 0;
        collectedLetters.Clear();
    }

    public void OnBubbleCollected(char letter)
    {
        bubblesCollected++;
        collectedLetters.Add(letter);
    }

    public List<char> GetCollectedLetters()
    {
        return collectedLetters;
    }

    public void OnPodiumTriggered()
    {
        if (bubblesCollected >= totalBubblesInLevel)
        {
            puzzleUI.OpenPuzzle();
        }
        else
        {
            StartCoroutine(ShowMessageThenRestart());
        }
    }

    // UPDATED METHOD
    public void SubmitAnswer(string submittedWord)
    {
        if (submittedWord.ToUpper() == wordToGuess.ToUpper())
        {
            StartCoroutine(HandleRightAnswer());
        }
        else
        {
            StartCoroutine(HandleWrongAnswer());
        }
    }

    // NEW COROUTINE
    private IEnumerator HandleRightAnswer()
    {
        resultTextUI.text = "Loop Broken!!";
        resultTextUI.gameObject.SetActive(true);

        yield return new WaitForSeconds(resultDisplayTime);

        // As requested, restarts the same scene if the answer is right
            SceneManager.LoadScene(mainMenuSceneName);
    }

    // NEW COROUTINE
    private IEnumerator HandleWrongAnswer()
    {
        resultTextUI.text = "Loop Continues...";
        resultTextUI.gameObject.SetActive(true);

        yield return new WaitForSeconds(resultDisplayTime);

        // As requested, loads the main menu if the answer is wrong
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private IEnumerator ShowMessageThenRestart()
    {
        collectBubblesMessageUI.SetActive(true);
        yield return new WaitForSeconds(3f);
        collectBubblesMessageUI.SetActive(false);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}