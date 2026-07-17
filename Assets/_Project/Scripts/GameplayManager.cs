using UnityEngine;
using UnityEngine.SceneManagement;

public class GameplayManager : MonoBehaviour
{
    public static GameplayManager Instance { get; private set; }

    [Header("Level Configuration")]
    [SerializeField] private string mainMenuSceneName = "Scene01_MainMenu";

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

    public void ExitToMainMenu()
    {
        Debug.Log("[GameplayManager] Exiting level. Wiping progress data cache so next run restarts at Day 1.");

        Time.timeScale = 1f;

        PlayerPrefs.DeleteKey("SavedCurrentDay");
        PlayerPrefs.DeleteKey("SavedSugarBalance");
        PlayerPrefs.Save();

        if (LoadingScreenManager.Instance != null)
        {
            LoadingScreenManager.Instance.InitiateLoadSequence(mainMenuSceneName);
        }
        else
        {
            Debug.LogWarning("[GameplayManager] LoadingScreenManager instance missing! Direct load fallback active.");
            SceneManager.LoadScene(mainMenuSceneName);
        }
    }

    public void ReloadCurrentLevel()
    {
        string currentActiveSceneName = SceneManager.GetActiveScene().name;
        Debug.Log($"[GameplayManager] Restarting day scene: {currentActiveSceneName} via Loading Screen...");

        Time.timeScale = 1f;

        if (LoadingScreenManager.Instance != null)
        {
            LoadingScreenManager.Instance.InitiateLoadSequence(currentActiveSceneName);
        }
        else
        {
            SceneManager.LoadScene(currentActiveSceneName);
        }
    }
}