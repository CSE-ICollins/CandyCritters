using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.InputSystem; 

public class LevelProgressManager : MonoBehaviour
{
    [Header("Manager References")]
    [SerializeField] private UIManager uiManager; 

    [Header("Timer UI Settings")]
    [SerializeField] private Slider timerSlider;
    [SerializeField] private float dayDurationInSeconds = 60f; 

    [Header("Live Text UI Displays")]
    [SerializeField] private TextMeshProUGUI ruinedTextDisplay;
    [SerializeField] private TextMeshProUGUI sugarTextDisplay;

    private float currentTimerValue = 0f;
    private int currentRuinedCount = 0;
    private bool isGameOver = false;

    private int currentDay = 1;
    private int currentSugarBalance = 200; 

    private void Start()
    {
        isGameOver = false;
        currentTimerValue = 0f;
        Time.timeScale = 1f; 

        PlacementManager.IsPlacementActive = true;

        currentDay = PlayerPrefs.GetInt("SavedCurrentDay", 1);
        
        currentSugarBalance = 200;
        PlayerPrefs.SetInt("SavedSugarBalance", currentSugarBalance);
        PlayerPrefs.Save();

        if (timerSlider != null)
        {
            timerSlider.minValue = 0f;
            timerSlider.maxValue = dayDurationInSeconds;
            timerSlider.value = dayDurationInSeconds; 
        }

        UpdateRecipeUI();
        UpdateSugarUI();
    }

    private void Update()
    {
        if (isGameOver) return;

        currentTimerValue += Time.deltaTime;
        
        if (timerSlider != null)
        {
            timerSlider.value = dayDurationInSeconds - currentTimerValue;
        }

        if (currentTimerValue >= dayDurationInSeconds)
        {
            TriggerDayVictory();
        }

        if (Keyboard.current != null && Keyboard.current.kKey.wasPressedThisFrame)
        {
            AddRuinedRecipe();
        }
    }

    public void AddRuinedRecipe()
    {
        if (isGameOver) return;

        currentRuinedCount++;
        UpdateRecipeUI();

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

    private void UpdateSugarUI()
    {
        if (sugarTextDisplay != null)
        {
            sugarTextDisplay.text = currentSugarBalance.ToString();
        }
    }

    public void AdjustSugarBalance(int amount)
    {
        currentSugarBalance += amount;
        if (currentSugarBalance < 0) currentSugarBalance = 0;
        
        UpdateSugarUI();
        
        PlayerPrefs.SetInt("SavedSugarBalance", currentSugarBalance);
        PlayerPrefs.Save();
    }

    public void CollectPhysicalSugar(int amount = 25)
    {
        if (isGameOver) return;

        Debug.Log($"[LevelProgressManager] Physical sugar cube collected! Adding +{amount} sugar to wallet.");
        AdjustSugarBalance(amount);
    }

    private void TriggerDayVictory()
    {
        isGameOver = true;
        PlacementManager.IsPlacementActive = false;

        int finalizedDayJustWon = currentDay;
        
        int savedRecipes = 20 - currentRuinedCount; 
        int liveScoreCalculated = savedRecipes * 500; 
        int moneyEarnedCalculated = savedRecipes * 10; 

        currentSugarBalance += moneyEarnedCalculated;

        currentDay++;
        
        PlayerPrefs.SetInt("SavedCurrentDay", currentDay);
        PlayerPrefs.SetInt("SavedSugarBalance", currentSugarBalance);
        PlayerPrefs.Save(); 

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
            uiManager.DisplayLoss(currentDay);
        }
    }

    public void AdvanceToNextDay()
    {
        Debug.Log("[LevelProgressManager] Progressing game state. Loading the next day layout scene...");

        Time.timeScale = 1f;

        if (LoadingScreenManager.Instance != null)
        {
            LoadingScreenManager.Instance.InitiateLoadSequence("Scene02_GameplayGrid");
        }
        else
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene("Scene02_GameplayGrid");
        }
    }

    [ContextMenu("Reset Saved Game Data")]
    public void ResetSavedData()
    {
        PlayerPrefs.DeleteAll();
        Debug.Log("Saved game data wiped! Next launch starts fresh at Day 1 with 200 Sugar.");
    }
}