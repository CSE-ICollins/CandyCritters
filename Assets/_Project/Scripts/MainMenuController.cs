using UnityEngine;

public class MainMenuController : MonoBehaviour
{
    [Header("Pause Canvas UI")]
    [SerializeField] private GameObject pauseCanvas; 

    private bool isPaused = false;
    
    public void Awake()
    {
        if (pauseCanvas != null) pauseCanvas.SetActive(false);  
        isPaused = false; 
    }
     
     public void TogglePause()
    {
        isPaused = !isPaused;

        if (pauseCanvas != null)
        {
            pauseCanvas.SetActive(isPaused);
        }

    }

     public void UnTogglePause()
    {
        isPaused = false;

        if (pauseCanvas != null) pauseCanvas.SetActive(false);  

        
    }
    






    
    public void PlayGame()
    {
        Debug.Log("[MainMenu] Play button clicked! Wiping old persistent records to guarantee a clean Day 1 start.");

        PlayerPrefs.DeleteKey("SavedCurrentDay");
        PlayerPrefs.DeleteKey("SavedSugarBalance");
        PlayerPrefs.DeleteKey("SavedTotalRecipesSaved");

        PlayerPrefs.Save();

        if (LoadingScreenManager.Instance != null)
        {
            LoadingScreenManager.Instance.InitiateLoadSequence("Scene02_GameplayGrid");
        }
        else
        {
            Debug.LogError("[MainMenu] LoadingScreenManager.Instance is null! Falling back to direct loading.");
            UnityEngine.SceneManagement.SceneManager.LoadScene("Scene02_GameplayGrid");
        }
    }

    public void QuitGame()
    {
        Debug.Log("[MainMenu] Quit button clicked! Closing the application loop...");
        Application.Quit();
    }
}