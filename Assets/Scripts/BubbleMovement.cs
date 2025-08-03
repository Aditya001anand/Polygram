using UnityEngine;
using TMPro;

public class BubbleMovement : MonoBehaviour
{
    [Header("Letter Display")]
    [SerializeField] private TextMeshPro letterText;

    public char letter { get; private set; }

    private float moveSpeed = 3f;
    private Path pathToFollow;
    private int waypointIndex = 0;
    
    // NEW: A switch to make sure we only collect this bubble once.
    private bool isCollected = false;

    void Update()
    {
        if (pathToFollow == null) { return; }

        if (waypointIndex < pathToFollow.waypoints.Count)
        {
            Vector3 targetPosition = pathToFollow.waypoints[waypointIndex].position;
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);

            if (Vector3.Distance(transform.position, targetPosition) < 0.1f)
            {
                waypointIndex++;
            }
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // NEW: If this bubble has already been collected, do nothing.
        if (isCollected) { return; }

        if (other.CompareTag("Player"))
        {
            // NEW: Flip the switch so this can't run again.
            isCollected = true;

            LevelManager.Instance.OnBubbleCollected(this.letter);
            
            AudioManager.Instance.PlaySfx(AudioManager.Instance.bubblePopSfx);
            
            Destroy(gameObject);
        }
    }

    public void SetPath(Path path)
    {
        pathToFollow = path;
    }

    public void SetLetter(char newLetter)
    {
        this.letter = newLetter;
        letterText.text = newLetter.ToString();
    }

    public void SetSpeed(float newSpeed)
    {
        moveSpeed = newSpeed;
    }
}