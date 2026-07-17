using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    [Header("Master Canvas Overlays")]
    [SerializeField] private GameObject victoryCanvas;
    [SerializeField] private GameObject loseCanvas;
    [SerializeField] private GameObject pauseCanvas; 

    [Header("Victory Summary Panel Text Elements")]
    [SerializeField] private TextMeshProUGUI victoryDayText;
    [SerializeField] private TextMeshProUGUI victoryScoreText;
    [SerializeField] private TextMeshProUGUI victoryRecipeText;
    [SerializeField] private TextMeshProUGUI victoryMoneyText;

    [Header("Defeat Summary Panel Text Elements")]
    [SerializeField] private TextMeshProUGUI defeatTitleOrBossText;

    private bool isPaused = false;

    private void Start()
    {
        Time.timeScale = 1f;

        if (victoryCanvas != null) victoryCanvas.SetActive(false);
        if (loseCanvas != null) loseCanvas.SetActive(false);
        if (pauseCanvas != null) pauseCanvas.SetActive(false); 
        
        isPaused = false;
    }

    private void Update()
    {
        bool escPressed = false;
        
        #if ENABLE_INPUT_SYSTEM
        if (UnityEngine.InputSystem.Keyboard.current != null)
        {
            escPressed = UnityEngine.InputSystem.Keyboard.current.escapeKey.wasPressedThisFrame || 
                         UnityEngine.InputSystem.Keyboard.current.pKey.wasPressedThisFrame;
        }
        #else
        escPressed = Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P);
        #endif

        if (escPressed)
        {
            if ((victoryCanvas != null && victoryCanvas.activeSelf) || (loseCanvas != null && loseCanvas.activeSelf)) 
                return;

            TogglePauseMenu();
        }
    }

    public void TogglePauseMenu()
    {
        if (pauseCanvas == null) return;

        isPaused = !isPaused;
        pauseCanvas.SetActive(isPaused);

        Time.timeScale = isPaused ? 0f : 1f;
    }

    public void DisplayVictory(int day, int score, int savedRecipes, int totalRecipes, int money)
    {
        Time.timeScale = 0f; 

        if (victoryCanvas != null)
        {
            victoryCanvas.SetActive(true);
        }

        if (victoryDayText != null) victoryDayText.text = $"DAY {day} COMPLETED!";
        if (victoryScoreText != null) victoryScoreText.text = $"FINAL SCORE: {score}";
        if (victoryRecipeText != null) victoryRecipeText.text = $"RECIPES CLEANED: {savedRecipes} / {totalRecipes}";
        if (victoryMoneyText != null) victoryMoneyText.text = $"+${money} EARNED";
    }

    public void DisplayLoss(int failedDay)
    {
        Time.timeScale = 0f; 

        if (loseCanvas != null)
        {
            loseCanvas.SetActive(true);

            if (defeatTitleOrBossText != null)
            {
                defeatTitleOrBossText.text = $"DAY {failedDay} FAILED\n\n\"DID NOT MEET QUOTA!\"";
            }
            
            Debug.Log("SUCCESS: Lose Canvas populated with live failure details.");
        }
        else
        {
            Debug.LogError("CRITICAL ERROR: You triggered a Loss state, but the 'Lose Canvas' slot is MISSING in your UIManager script inspector!");
        }
    }

    public void RestartDay()
    {
        Time.timeScale = 1f; 
        
        string currentActiveSceneName = SceneManager.GetActiveScene().name;

        if (LoadingScreenManager.Instance != null)
        {
            LoadingScreenManager.Instance.InitiateLoadSequence(currentActiveSceneName);
        }
        else
        {
            SceneManager.LoadScene(currentActiveSceneName);
        }
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        
        if (LoadingScreenManager.Instance != null)
        {
            LoadingScreenManager.Instance.InitiateLoadSequence("Scene01_MainMenu");
        }
        else
        {
            SceneManager.LoadScene("Scene01_MainMenu");
        }
    }
}