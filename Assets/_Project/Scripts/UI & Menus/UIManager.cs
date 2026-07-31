using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("HUD Displays")]
    [SerializeField] private TextMeshProUGUI dayHUDText;

    [Header("Pause Canvas UI")]
    [SerializeField] private GameObject pauseCanvas; 

    [Header("Victory Canvas UI")]
    [SerializeField] private GameObject victoryCanvas;
    [SerializeField] private TextMeshProUGUI victoryTitleText;
    [SerializeField] private TextMeshProUGUI victoryScoreText;
    [SerializeField] private TextMeshProUGUI victoryRecipeStatsText;

    [Header("Defeat Canvas UI")]
    [SerializeField] private GameObject defeatCanvas;
    [SerializeField] private TextMeshProUGUI defeatDayFailedText;   
    [SerializeField] private TextMeshProUGUI defeatFinalScoreText;  
    [SerializeField] private TextMeshProUGUI defeatRecipesRuinedText; 

    private bool isPaused = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        
        if (pauseCanvas != null) pauseCanvas.SetActive(false);
        if (victoryCanvas != null) victoryCanvas.SetActive(false);
        if (defeatCanvas != null) defeatCanvas.SetActive(false);

        Time.timeScale = 1f;
        isPaused = false;
    }

    
    public void TogglePause()
    {
        isPaused = !isPaused;

        if (pauseCanvas != null)
        {
            pauseCanvas.SetActive(isPaused);
        }

        Time.timeScale = isPaused ? 0f : 1f;
        PlacementManager.IsPlacementActive = !isPaused;
    }

    public void ResumeGame()
    {
        isPaused = false;

        if (pauseCanvas != null)
        {
            pauseCanvas.SetActive(false);
        }

        Time.timeScale = 1f;
        PlacementManager.IsPlacementActive = true;
    }

    
    public void UpdateHUDDayText(int currentDay)
    {
        if (dayHUDText != null)
        {
            dayHUDText.text = $"Day {currentDay}";
        }
    }

    
    public void DisplayVictory(int day, int score, int totalRecipesSaved)
    {
        if (victoryTitleText != null) 
        {
            victoryTitleText.text = $"DAY {day} COMPLETE!";
        }
            
        if (victoryScoreText != null) 
        {
            victoryScoreText.text = $"FINAL SCORE: ${score}";
        }
            
        if (victoryRecipeStatsText != null) 
        {
            
            victoryRecipeStatsText.text = $"TOTAL RECIPES SOLD: {totalRecipesSaved}";
        }

        if (victoryCanvas != null) 
        {
            victoryCanvas.SetActive(true);
        }

        Time.timeScale = 0f;
    }

    public void DisplayLoss(int dayFailed, int finalScoreMoney, int recipesRuined, int maxRecipes)
    {
        if (defeatDayFailedText != null) 
        {
            defeatDayFailedText.text = $"DAY FAILED: Day {dayFailed}";
        }

        if (defeatFinalScoreText != null) 
        {
            defeatFinalScoreText.text = $"FINAL SCORE: ${finalScoreMoney}";
        }

        if (defeatRecipesRuinedText != null) 
        {
            defeatRecipesRuinedText.text = $"RECIPES RUINED: {recipesRuined}/{maxRecipes}";
        }

        if (defeatCanvas != null) 
        {
            defeatCanvas.SetActive(true);
        }

        Time.timeScale = 0f;
    }
}