using UnityEngine;
using UnityEngine.SceneManagement;

public class GameplayManager : MonoBehaviour
{
    public static GameplayManager Instance { get; private set; }

    [Header("Level Configuration")]
    [SerializeField] private int mainMenuSceneIndex = 1;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// Call this from your Game Over defeat pop-ups or Main Menu exit buttons to reset the loop.
    /// </summary>
    public void ExitToMainMenu()
    {
        Debug.Log("[GameplayManager] Exiting level. Wiping progress data cache so next run restarts at Day 1.");

        // Unfreeze time state variables
        Time.timeScale = 1f;

        // Clean registry profiles completely so data loops return clean
        PlayerPrefs.DeleteKey("SavedCurrentDay");
        PlayerPrefs.DeleteKey("SavedSugarBalance");
        PlayerPrefs.Save();

        if (LoadingScreenManager.Instance != null)
        {
            LoadingScreenManager.Instance.InitiateLoadSequence(mainMenuSceneIndex);
        }
        else
        {
            Debug.LogWarning("[GameplayManager] LoadingScreenManager instance missing! Direct load fallback active.");
            SceneManager.LoadScene(mainMenuSceneIndex);
        }
    }

    /// <summary>
    /// Restarts the current challenge day using the global loading screen structure.
    /// </summary>
    public void ReloadCurrentLevel()
    {
        int currentActiveIndex = SceneManager.GetActiveScene().buildIndex;
        Debug.Log($"[GameplayManager] Restarting day index: {currentActiveIndex} via Loading Screen...");

        Time.timeScale = 1f;

        if (LoadingScreenManager.Instance != null)
        {
            LoadingScreenManager.Instance.InitiateLoadSequence(currentActiveIndex);
        }
        else
        {
            SceneManager.LoadScene(currentActiveIndex);
        }
    }
}