using UnityEngine;
using UnityEngine.SceneManagement;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance { get; private set; }

    [SerializeField] private AudioSource audioSource;

    private void Awake()
    {
        
        if (transform.parent != null)
        {
            transform.SetParent(null);
        }

        // Singleton pattern implementation
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }

        // Prevent scene 3D audio listeners from cutting off or changing music volume
        if (audioSource != null)
        {
            audioSource.spatialBlend = 0f; // Pure 2D sound
            audioSource.ignoreListenerPause = true; // Plays even if Time.timeScale = 0 or listeners pause
        }
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Keep playing if scene unloading momentarily disrupted playback
        if (audioSource != null && !audioSource.isPlaying)
        {
            audioSource.Play();
        }
    }
}