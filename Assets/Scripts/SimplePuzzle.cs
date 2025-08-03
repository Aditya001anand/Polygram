using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SimplePuzzle : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private List<Button> letterButtons;
    [SerializeField] private List<TextMeshProUGUI> answerSlots;
    [SerializeField] private Button submitButton;
    [SerializeField] private Button clearButton;

    private int currentAnswerIndex = 0;

    void Start()
    {
        // Add listeners to the main action buttons
        submitButton.onClick.AddListener(OnSubmitButtonPressed);
        clearButton.onClick.AddListener(OnClearButtonPressed);

        // Programmatically add listeners to each letter button
        for (int i = 0; i < letterButtons.Count; i++)
        {
            int buttonIndex = i; // Important to store the index like this for the listener
            letterButtons[i].onClick.AddListener(() => OnLetterButtonPressed(buttonIndex));
        }
    }

    public void OpenPuzzle()
    {
        gameObject.SetActive(true);
        SetupPuzzle();
    }

    void SetupPuzzle()
    {
        List<char> collectedLetters = LevelManager.Instance.GetCollectedLetters();
        OnClearButtonPressed(); // Clear the board first

        // Set the text for each button based on the collected letters
        for (int i = 0; i < letterButtons.Count; i++)
        {
            if (i < collectedLetters.Count)
            {
                letterButtons[i].GetComponentInChildren<TextMeshProUGUI>().text = collectedLetters[i].ToString();
                letterButtons[i].interactable = true; // Make sure it's clickable
            }
            else
            {
                // If not enough letters collected, keep button blank and disabled
                letterButtons[i].GetComponentInChildren<TextMeshProUGUI>().text = "";
                letterButtons[i].interactable = false;
            }
        }
    }

    void OnLetterButtonPressed(int buttonIndex)
    {
        if (currentAnswerIndex < answerSlots.Count)
        {
            // Get the letter from the clicked button
            string letter = letterButtons[buttonIndex].GetComponentInChildren<TextMeshProUGUI>().text;
            
            // Put the letter in the next available answer slot
            answerSlots[currentAnswerIndex].text = letter;
            
            letterButtons[buttonIndex].interactable = false; // Disable the button
            currentAnswerIndex++;
        }
    }

    void OnClearButtonPressed()
    {
        // Reset the answer slots
        foreach (var slot in answerSlots)
        {
            slot.text = "_";
        }
        currentAnswerIndex = 0;

        // Re-enable all the letter buttons that have a letter
        foreach (var button in letterButtons)
        {
            if (button.GetComponentInChildren<TextMeshProUGUI>().text != "")
            {
                button.interactable = true;
            }
        }
    }

    void OnSubmitButtonPressed()
    {
        string submittedWord = "";
        foreach (var slot in answerSlots)
        {
            submittedWord += slot.text;
        }

        if (submittedWord.Contains("_")) return; // Don't submit an incomplete answer

        LevelManager.Instance.SubmitAnswer(submittedWord);
    }
}