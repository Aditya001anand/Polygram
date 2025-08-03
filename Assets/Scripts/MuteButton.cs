using UnityEngine;
using UnityEngine.UI;

public class MuteButton : MonoBehaviour
{
    [Header("Button Sprites")]
    [SerializeField] private Sprite soundOnIcon;
    [SerializeField] private Sprite soundOffIcon;

    [Header("Button Component")]
    [SerializeField] private Image buttonImage;

    // Static variable to save the mute state across scenes
    private static bool isMuted = false;

    private void Start()
    {
        // Add a listener to this button to call our ToggleMute function
        GetComponent<Button>().onClick.AddListener(ToggleMute);

        // Update the button's look based on the saved state
        UpdateVisuals();
    }

    private void ToggleMute()
    {
        // Flip the muted state
        isMuted = !isMuted;

        // Set the volume of all audio in the game
        AudioListener.volume = isMuted ? 0 : 1;

        // Update the button's icon
        UpdateVisuals();
    }

    private void UpdateVisuals()
    {
        // Change the sprite based on whether the sound is muted or not
        if (isMuted)
        {
            buttonImage.sprite = soundOffIcon;
        }
        else
        {
            buttonImage.sprite = soundOnIcon;
        }
    }
}