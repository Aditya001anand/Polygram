using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro; // Remember to use TextMeshPro

public class PuzzleUI : MonoBehaviour
{
    [Header("UI Prefabs")]
    [SerializeField] private GameObject letterUIPrefab;
    [SerializeField] private GameObject slotUIPrefab;

    [Header("UI Holders")]
    [SerializeField] private Transform letterHolder; // The 'bank' for collected letters
    [SerializeField] private Transform wordSlotsHolder; // The 'answer' area

    // Called by the LevelManager to set up and show the puzzle
    public void OpenPuzzle()
    {
        gameObject.SetActive(true);
        ClearPuzzle();
        BuildPuzzle();
    }

    private void BuildPuzzle()
    {
        string word = LevelManager.Instance.wordToGuess;
        List<char> collectedLetters = LevelManager.Instance.GetCollectedLetters();

        // Create the answer slots
        for (int i = 0; i < word.Length; i++)
        {
            Instantiate(slotUIPrefab, wordSlotsHolder);
        }

        // Create the draggable letters in the 'bank'
        foreach (char letter in collectedLetters)
        {
            GameObject letterInstance = Instantiate(letterUIPrefab, letterHolder);
            letterInstance.GetComponentInChildren<TextMeshProUGUI>().text = letter.ToString();
        }
    }

    private void ClearPuzzle()
    {
        foreach (Transform child in letterHolder) { Destroy(child.gameObject); }
        foreach (Transform child in wordSlotsHolder) { Destroy(child.gameObject); }
    }

    // This method will be called by your "Submit" button
    public void OnSubmitButtonPressed()
    {
        string submittedWord = "";
        foreach (Transform slotTransform in wordSlotsHolder)
        {
            // Check if a letter has been placed in the slot
            if (slotTransform.childCount > 0)
            {
                // Get the letter from the text component of the child
                submittedWord += slotTransform.GetChild(0).GetComponentInChildren<TextMeshProUGUI>().text;
            }
        }

        // Tell the LevelManager to check the answer
        LevelManager.Instance.SubmitAnswer(submittedWord);
        gameObject.SetActive(false); // Close the puzzle UI
    }
}