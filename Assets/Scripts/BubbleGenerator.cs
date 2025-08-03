using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq; // Add this line to use the shuffling method

public class BubbleGenerator : MonoBehaviour
{
    [Header("Level Settings")]
    [SerializeField] private string wordToGuess = "LOOP";

    [Header("Spawning Settings")]
    [SerializeField] private float spawnDelay = 0.8f;
    [SerializeField] private Vector2 speedRange = new Vector2(2f, 4f);

    [Header("Object References")]
    [SerializeField] private GameObject bubblePrefab;
    [SerializeField] private Path bubblePath;

    void Start()
    {
        if (bubblePrefab == null || bubblePath == null || bubblePath.waypoints.Count == 0)
        {
            Debug.LogError("BubbleGenerator is not set up correctly!");
            return;
        }

        LevelManager.Instance.SetLevelWord(wordToGuess);
        StartCoroutine(SpawnBubblesWithDelay());
    }

    IEnumerator SpawnBubblesWithDelay()
    {
        // NEW: Convert the word into a list of characters
        List<char> lettersToSpawn = new List<char>(wordToGuess.ToUpper());

        // NEW: Shuffle that list into a random order
        lettersToSpawn = lettersToSpawn.OrderBy(x => Random.value).ToList();

        // Loop through the new, shuffled list of letters
        foreach (char letter in lettersToSpawn)
        {
            GameObject bubbleInstance = Instantiate(bubblePrefab, bubblePath.waypoints[0].position, Quaternion.identity);
            BubbleMovement bubbleScript = bubbleInstance.GetComponent<BubbleMovement>();

            if (bubbleScript != null)
            {
                float randomSpeed = Random.Range(speedRange.x, speedRange.y);
                bubbleScript.SetPath(bubblePath);
                bubbleScript.SetLetter(letter);
                bubbleScript.SetSpeed(randomSpeed);
            }
            
            yield return new WaitForSeconds(spawnDelay);
        }
    }
}