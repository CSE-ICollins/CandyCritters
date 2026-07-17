using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    [Header("Master Canvas Overlays")]
    [SerializeField] private GameObject victoryCanvas;
    [SerializeField] private GameObject loseCanvas;
    [SerializeField] private GameObject pauseCanvas; // Force-hides on frame one to prevent immediate popups!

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
        // Force unfreeze game simulation timeline just in case!
        Time.timeScale = 1f;

        // Clean safety initialization: Force all panel states closed on boot!
        if (victoryCanvas != null) victoryCanvas.SetActive(false);
        if (loseCanvas != null) loseCanvas.SetActive(false);
        if (pauseCanvas != null) pauseCanvas.SetActive(false); 
        
        isPaused = false;
    }

    private void Update()
    {
        // Bulletproof input tracking that checks both legacy input and New Input System states safely!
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
            // Do not allow pausing if the player already cleared or failed the level
            if ((victoryCanvas != null && victoryCanvas.activeSelf) || (loseCanvas != null && loseCanvas.activeSelf)) 
                return;

            TogglePauseMenu();
        }
    }

    // --- PAUSE TOGGLE PIPELINE ---
    public void TogglePauseMenu()
    {
        if (pauseCanvas == null) return;

        isPaused = !isPaused;
        pauseCanvas.SetActive(isPaused);

        // Freeze time when paused, unfreeze when resuming
        Time.timeScale = isPaused ? 0f : 1f;
    }

    // --- VICTORY DISPLAY PIPELINE ---
    public void DisplayVictory(int day, int score, int savedRecipes, int totalRecipes, int money)
    {
        Time.timeScale = 0f; // Freeze game simulation updates safely

        if (victoryCanvas != null)
        {
            victoryCanvas.SetActive(true);
        }

        // Populating the UI text strings dynamically using the live metrics passed down!
        if (victoryDayText != null) victoryDayText.text = $"DAY {day} COMPLETED!";
        if (victoryScoreText != null) victoryScoreText.text = $"FINAL SCORE: {score}";
        if (victoryRecipeText != null) victoryRecipeText.text = $"RECIPES CLEANED: {savedRecipes} / {totalRecipes}";
        if (victoryMoneyText != null) victoryMoneyText.text = $"+${money} EARNED";
    }

    // --- DEFEAT DISPLAY PIPELINE ---
    public void DisplayLoss(int failedDay)
    {
        Time.timeScale = 0f; // Instantly freeze timeline clocks so timer cannot auto-reset!

        if (loseCanvas != null)
        {
            loseCanvas.SetActive(true);

            // Dynamically change evaluation text so you know exactly which day was lost!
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

    // --- COMPONENT BUTTON RECONCILES ---
    public void RestartDay()
    {
        Time.timeScale = 1f; // Ensure time passes normally inside the fresh scene!
        
        // Route through our loading screen to reload the current level cleanly
        if (LoadingScreenManager.Instance != null)
        {
            LoadingScreenManager.Instance.InitiateLoadSequence(SceneManager.GetActiveScene().buildIndex);
        }
        else
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        
        // Route through our loading screen to return back to the menu (Index 1)
        if (LoadingScreenManager.Instance != null)
        {
            LoadingScreenManager.Instance.InitiateLoadSequence(1);
        }
        else
        {
            SceneManager.LoadScene(1);
        }
    }
}