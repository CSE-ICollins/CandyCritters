using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameplayHUDController : MonoBehaviour
{
    [Header("Timer Settings")]
    [SerializeField] private Slider timerSlider;
    [SerializeField] private TextMeshProUGUI dayText;
    public float dayDurationISeconds = 60f;
    private float timeRemaining;

    [Header("Counter Text References")]
    // [SerializeField] private TextMeshProUGUI sugarText;
    [SerializeField] private TextMeshProUGUI moneyText;
    [SerializeField] private TextMeshProUGUI ruinedRecipesText;

    // private int currentMoney = 0;
    // private int currentRuined = 0;
    // private int maxRuined = 20;

    private void Start()
    {
        timeRemaining = dayDurationISeconds;
        if (timerSlider != null)
        {
            timerSlider.maxValue = dayDurationISeconds;
            timerSlider.value = dayDurationISeconds;
        }
        Invoke(nameof(UpdateHUDVisuals), 0.1f); 
    }
    private void Update()
    {
        if (timeRemaining > 0)
        {
            timeRemaining -= Time.deltaTime;
            if (timerSlider != null)
            {
                timerSlider.value = timeRemaining;
            }
        }
        else
        {
           Debug.Log("GameplayHUDController: Day timer has expired. Triggering end-of-day logic.");
           if (ProgressionLoopManager.Instance != null)
           {
               ProgressionLoopManager.Instance.AdvanceDay();
               Debug.Log($"GameplayHUDController: Advanced to Day {ProgressionLoopManager.Instance.GetCurrentDay()}.");
           }
           else
           {
               Debug.LogError("GameplayHUDController: ProgressionLoopManager.Instance is null. Cannot advance day.");
           }
           timeRemaining = dayDurationISeconds; // Reset timer for next day
        }
    }

    public void UpdateHUDVisuals()
    {
        if (ProgressionLoopManager.Instance != null)
        {
            dayText.text = "Day " + ProgressionLoopManager.Instance.GetCurrentDay().ToString("D3");
            moneyText.text = "$" + ProgressionLoopManager.Instance.GetMoney().ToString("D3");
            //sugarText.text = ProgressionLoopManager.Instance.CurrentSugar.ToString("D3");
            ruinedRecipesText.text = ProgressionLoopManager.Instance.GetRuinedRecipes() + " / 20";
        }
        else
        {
            dayText.text = "Day 001";
            moneyText.text = "$000";
            ruinedRecipesText.text = "0 / 20";
            Debug.LogWarning("hud waiting for progrssion loop manager to load from main menu...");
        }

        
    }




 }
