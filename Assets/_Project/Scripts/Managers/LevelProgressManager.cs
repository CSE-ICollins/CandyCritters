using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.InputSystem; // Using New Input System tracking framework!

public class LevelProgressManager : MonoBehaviour
{
    [Header("Manager References")]
    [SerializeField] private UIManager uiManager; 

    [Header("Timer UI Settings")]
    [Tooltip("Drag the Slider component of your orange TimerBar here")]
    [SerializeField] private Slider timerSlider;
    [SerializeField] private float dayDurationInSeconds = 60f; // Total day length

    [Header("Live Text UI Displays")]
    [Tooltip("Drag your RuinedRecipeCounter TextMeshPro component here")]
    [SerializeField] private TextMeshProUGUI ruinedTextDisplay;
    
    [Tooltip("Drag your Sugar Counter TextMeshPro component here")]
    [SerializeField] private TextMeshProUGUI sugarTextDisplay;

    // Core state tracking parameters
    private float currentTimerValue = 0f;
    private int currentRuinedCount = 0;
    private bool isGameOver = false;

    // Profile Account parameters
    private int currentDay = 1;
    private int currentSugarBalance = 500; // Live gameplay balance tracking

    private void Start()
    {
        isGameOver = false;
        currentTimerValue = 0f;
        Time.timeScale = 1f; // Always unfreeze game time on frame one!

        // Force placement system raycasts to wake up for the fresh day
        PlacementManager.IsPlacementActive = true;

        // Fetch saved profile stats (Defaults to Day 1 and 500 Sugar if brand new profile!)
        currentDay = PlayerPrefs.GetInt("SavedCurrentDay", 1);
        currentSugarBalance = PlayerPrefs.GetInt("SavedSugarBalance", 500); 

        // Configure visual clock bar values to start completely full
        if (timerSlider != null)
        {
            timerSlider.minValue = 0f;
            timerSlider.maxValue = dayDurationInSeconds;
            timerSlider.value = dayDurationInSeconds; 
        }

        // Initialize visual text elements instantly on frame one
        UpdateRecipeUI();
        UpdateSugarUI();
    }

    private void Update()
    {
        if (isGameOver) return;

        // Progress clock time forward
        currentTimerValue += Time.deltaTime;
        
        if (timerSlider != null)
        {
            // Visual subtraction drains the bar toward empty as time runs out!
            timerSlider.value = dayDurationInSeconds - currentTimerValue;
        }

        // VICTORY CRITERIA: Timer matches target day length
        if (currentTimerValue >= dayDurationInSeconds)
        {
            TriggerDayVictory();
        }

        // Safe keyboard read checking the 'K' key via modern Input System
        if (Keyboard.current != null && Keyboard.current.kKey.wasPressedThisFrame)
        {
            AddRuinedRecipe();
        }
    }

    // --- RECIPE TRACKING ---
    public void AddRuinedRecipe()
    {
        if (isGameOver) return;

        currentRuinedCount++;
        UpdateRecipeUI();

        // LOSS CRITERIA: 20 or more recipes are ruined
        if (currentRuinedCount >= 20)
        {
            TriggerDayFailure();
        }
    }

    private void UpdateRecipeUI()
    {
        if (ruinedTextDisplay != null)
        {
            ruinedTextDisplay.text = $"{currentRuinedCount} / 20";
        }
    }

    // --- SUGAR CURRENCY TRACKING ---
    private void UpdateSugarUI()
    {
        if (sugarTextDisplay != null)
        {
            sugarTextDisplay.text = currentSugarBalance.ToString();
        }
    }

    // Call this whenever player collects/buys sugar in-game
    public void AdjustSugarBalance(int amount)
    {
        currentSugarBalance += amount;
        if (currentSugarBalance < 0) currentSugarBalance = 0;
        
        UpdateSugarUI();
        
        PlayerPrefs.SetInt("SavedSugarBalance", currentSugarBalance);
        PlayerPrefs.Save();
    }

    // NEW METHOD: Call this from your physical sugar cube click-collection script!
    public void CollectPhysicalSugar(int amount = 25)
    {
        if (isGameOver) return;

        Debug.Log($"[LevelProgressManager] Physical sugar cube collected! Adding +{amount} sugar to wallet.");
        AdjustSugarBalance(amount);
    }

    // --- GAME OVER BRANCHES ---
    private void TriggerDayVictory()
    {
        isGameOver = true;
        PlacementManager.IsPlacementActive = false;

        // Save progress tracking to memory profile
        int finalizedDayJustWon = currentDay;
        
        // Calculate metrics
        int savedRecipes = 20 - currentRuinedCount; 
        int liveScoreCalculated = savedRecipes * 500; 
        int moneyEarnedCalculated = savedRecipes * 10; 

        // --- CRITICAL BALANCE ADDITION FIX ---
        // Credit the earnings directly into your ongoing wallet balance!
        currentSugarBalance += moneyEarnedCalculated;

        // Advance day counter
        currentDay++;
        
        // Save the updated day AND the new rich balance profile to disk memory!
        PlayerPrefs.SetInt("SavedCurrentDay", currentDay);
        PlayerPrefs.SetInt("SavedSugarBalance", currentSugarBalance);
        PlayerPrefs.Save(); 

        // Signal the UIManager blackboard window to render real metrics
        if (uiManager != null)
        {
            uiManager.DisplayVictory(finalizedDayJustWon, liveScoreCalculated, savedRecipes, 20, moneyEarnedCalculated);
        }
    }

    private void TriggerDayFailure()
    {
        isGameOver = true;
        PlacementManager.IsPlacementActive = false;
        
        if (uiManager != null)
        {
            // Pass the active day value down so the defeat screen reads correctly
            uiManager.DisplayLoss(currentDay);
        }
    }

    // --- BUTTON CALLBACK FUNCTION ---
    // Link your Next Day Button directly to this function in the inspector!
    public void AdvanceToNextDay()
    {
        Debug.Log("[LevelProgressManager] Progressing game state. Loading the next day layout scene...");

        // Unfreeze time state configurations before loading the next scene context
        Time.timeScale = 1f;

        // Route through our Global Loading Screen manager to load the gameplay grid cleanly (Scene Index 2)
        if (LoadingScreenManager.Instance != null)
        {
            LoadingScreenManager.Instance.InitiateLoadSequence(2);
        }
        else
        {
            // Direct load fallback if booting directly into scene context
            UnityEngine.SceneManagement.SceneManager.LoadScene(2);
        }
    }

    // INSPECTOR TOOL: Right click the component name in Editor to reset test values to defaults
    [ContextMenu("Reset Saved Game Data")]
    public void ResetSavedData()
    {
        PlayerPrefs.DeleteAll();
        Debug.Log("Saved game data wiped! Next launch starts fresh at Day 1 with 500 Sugar.");
    }
}