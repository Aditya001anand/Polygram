using UnityEngine;

public class AudioManager : MonoBehaviour
{
    // Singleton pattern to ensure only one instance exists
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    [SerializeField] public AudioSource musicSource;
    [SerializeField] public AudioSource sfxSource;

    [Header("Sound Effects")]
    [SerializeField] public AudioClip hurdleBumpSfx;
    [SerializeField] public AudioClip bubblePopSfx;
    [SerializeField] public AudioClip playerDeathSfx;

    private void Awake()
    {
        // Singleton setup
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Don't destroy this object when loading new scenes
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Public method to play a sound effect
    public void PlaySfx(AudioClip clip)
    {
        sfxSource.PlayOneShot(clip);
    }
}