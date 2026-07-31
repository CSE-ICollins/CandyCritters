using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LevelProgressManager : MonoBehaviour
{
    [Header("Manager References")]
    [SerializeField] private UIManager uiManager; 

    [Header("Timer UI Settings")]
    [SerializeField] private Slider timerSlider;
    [SerializeField] private float dayDurationInSeconds = 60f; 

    [Header("Overtime Settings")]
    [SerializeField] private string enemyTag = "Enemy";

    [Header("Live Text UI Displays")]
    [SerializeField] private TextMeshProUGUI recipeTextDisplay; 
    [SerializeField] private TextMeshProUGUI sugarTextDisplay;

    private float currentTimerValue = 0f;
    private bool isGameOver = false;
    private bool isWaitingForEnemiesToDie = false;

    private int currentDay = 1;
    private int currentSugarBalance = 200; 
    
    private int maxRecipes = 3;
    private int currentRecipesRemaining = 3;

    
    private int totalSavedRecipesAccumulated = 0;

    private void Awake()
    {
        if (uiManager == null)
        {
            uiManager = FindAnyObjectByType<UIManager>(FindObjectsInactive.Exclude);
        }

        currentDay = PlayerPrefs.GetInt("SavedCurrentDay", 1);
        currentSugarBalance = PlayerPrefs.GetInt("SavedSugarBalance", 200);
        
        
        totalSavedRecipesAccumulated = PlayerPrefs.GetInt("SavedTotalRecipesSaved", 0);

        int currentWeek = ((currentDay - 1) / 7) + 1;
        maxRecipes = currentWeek + 2; 
        currentRecipesRemaining = maxRecipes;
    }

    private void Start()
    {
        isGameOver = false;
        isWaitingForEnemiesToDie = false;
        currentTimerValue = 0f;
        Time.timeScale = 1f; 

        PlacementManager.IsPlacementActive = true;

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

        if (uiManager != null)
        {
            uiManager.UpdateHUDDayText(currentDay);
        }
    }

    private void LateUpdate()
    {
        if (Time.frameCount <= 2)
        {
            UpdateRecipeUI();
            UpdateSugarUI();
        }
    }

    private void Update()
    {
        if (isGameOver) return;

        
        if (currentTimerValue < dayDurationInSeconds)
        {
            currentTimerValue += Time.deltaTime;
            
            if (timerSlider != null)
            {
                timerSlider.value = dayDurationInSeconds - currentTimerValue;
            }

            if (currentTimerValue >= dayDurationInSeconds)
            {
                currentTimerValue = dayDurationInSeconds;
                if (timerSlider != null) timerSlider.value = 0f;

                isWaitingForEnemiesToDie = true;

                if (WaveManager.Instance != null)
                {
                    WaveManager.Instance.StopSpawning();
                }
            }
        }

        
        if (isWaitingForEnemiesToDie)
        {
            int remainingEnemies = GameObject.FindGameObjectsWithTag(enemyTag).Length;

            if (remainingEnemies == 0)
            {
                isWaitingForEnemiesToDie = false;
                TriggerDayVictory();
            }
        }
    }

    public void AddRuinedRecipe()
    {
        if (isGameOver) return;

        currentRecipesRemaining--;
        if (currentRecipesRemaining < 0) currentRecipesRemaining = 0;

        UpdateRecipeUI();

        if (currentRecipesRemaining <= 0)
        {
            TriggerDayFailure();
        }
    }

    private void UpdateRecipeUI()
    {
        if (recipeTextDisplay != null)
        {
            recipeTextDisplay.text = $"{currentRecipesRemaining} / {maxRecipes}";
        }
    }

    private void UpdateSugarUI()
    {
        if (sugarTextDisplay != null)
        {
            sugarTextDisplay.text = FormatAmount(currentSugarBalance);
        }
    }

    public string FormatAmount(int amount)
    {
        if (amount >= 1_000_000)
        {
            return (amount / 1_000_000f).ToString("0.#") + "M";
        }
        if (amount >= 1_000)
        {
            return (amount / 1_000f).ToString("0.#") + "k";
        }
        return amount.ToString();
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

        if (ProgressionLoopManager.Instance != null)
        {
            ProgressionLoopManager.Instance.SetMoney(currentSugarBalance);
        }
        else
        {
            PlayerPrefs.SetInt("SavedSugarBalance", currentSugarBalance);
            PlayerPrefs.Save();
        }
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
        int savedThisDay = currentRecipesRemaining; 
        
        
        totalSavedRecipesAccumulated += savedThisDay;

        int moneyEarnedCalculated = savedThisDay * 10; 
        currentSugarBalance += moneyEarnedCalculated;

        
        PlayerPrefs.SetInt("SavedTotalRecipesSaved", totalSavedRecipesAccumulated);

        if (ProgressionLoopManager.Instance != null)
        {
            ProgressionLoopManager.Instance.AddMoney(moneyEarnedCalculated);
        }
        else
        {
            PlayerPrefs.SetInt("SavedSugarBalance", currentSugarBalance);
            PlayerPrefs.Save(); 
        }

        if (uiManager != null)
        {
            
            uiManager.DisplayVictory(finalizedDayJustWon, currentSugarBalance, totalSavedRecipesAccumulated);
        }
    }

    private void TriggerDayFailure()
    {
        isGameOver = true;
        PlacementManager.IsPlacementActive = false;
        
        if (uiManager != null)
        {
            int recipesRuined = maxRecipes - currentRecipesRemaining;
            uiManager.DisplayLoss(currentDay, currentSugarBalance, recipesRuined, maxRecipes);
        }
    }

    [ContextMenu("Reset Saved Game Data")]
    public void ResetSavedData()
    {
        PlayerPrefs.DeleteAll();
    }
}