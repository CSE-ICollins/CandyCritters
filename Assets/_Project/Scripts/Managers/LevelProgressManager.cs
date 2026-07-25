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
    private int currentSugarBalance = 50; 
    
    private int maxRecipes = 5;

    private void Start()
    {
        isGameOver = false;
        currentTimerValue = 0f;
        Time.timeScale = 1f; 

        PlacementManager.IsPlacementActive = true;

        currentDay = PlayerPrefs.GetInt("SavedCurrentDay", 1);
        currentSugarBalance = PlayerPrefs.GetInt("SavedSugarBalance", 50);
        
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

       
    }

    public void AddRuinedRecipe()
    {
        if (isGameOver) return;

        currentRuinedCount++;
        UpdateRecipeUI();

        if (currentRuinedCount >= maxRecipes)
        {
            TriggerDayFailure();
        }
    }

    private void UpdateRecipeUI()
    {
        if (ruinedTextDisplay != null)
        {
            ruinedTextDisplay.text = $"{currentRuinedCount} / {maxRecipes}";
        }
    }

    private void UpdateSugarUI()
    {
        if (sugarTextDisplay != null)
        {
            sugarTextDisplay.text = currentSugarBalance.ToString();
        }
    }

    public bool HasEnoughSugar(int amount)
    {
        return currentSugarBalance >= amount;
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

        AdjustSugarBalance(amount);
    }

    private void TriggerDayVictory()
    {
        isGameOver = true;
        PlacementManager.IsPlacementActive = false;

        int finalizedDayJustWon = currentDay;
        
        int savedRecipes = maxRecipes - currentRuinedCount; 
        int liveScoreCalculated = savedRecipes * 500; 
        int moneyEarnedCalculated = savedRecipes * 10; 

        currentSugarBalance += moneyEarnedCalculated;

        currentDay++;
        
        PlayerPrefs.SetInt("SavedCurrentDay", currentDay);
        PlayerPrefs.SetInt("SavedSugarBalance", currentSugarBalance);
        PlayerPrefs.Save(); 

        if (uiManager != null)
        {
            uiManager.DisplayVictory(finalizedDayJustWon, liveScoreCalculated, savedRecipes, maxRecipes, moneyEarnedCalculated);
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
    }
}