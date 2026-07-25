using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameplayHUDController : MonoBehaviour
{
    [Header("Timer & Day Settings")]
    [SerializeField] private Slider timerSlider;
    [SerializeField] private TextMeshProUGUI dayText;
    public float dayDurationISeconds = 60f;
    private float timeRemaining;

    [Header("Counter Text References")]
    [SerializeField] private TextMeshProUGUI moneyText;
    [SerializeField] private TextMeshProUGUI ruinedRecipesText;

    [Header("Pause Menu UI")]
    [SerializeField] private GameObject pauseCanvas; 

    private bool isPaused = false;

    private void Start()
    {
        timeRemaining = dayDurationISeconds;
        if (timerSlider != null)
        {
            timerSlider.maxValue = dayDurationISeconds;
            timerSlider.value = dayDurationISeconds;
        }
        
        // Ensure Pause Menu is closed at start
        if (pauseCanvas != null)
        {
            pauseCanvas.SetActive(false);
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

        // 2. Hotkey for Pause Menu (ESC or P key)
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P))
        {
            TogglePause();
        }
    }

    public void UpdateHUDVisuals()
    {
        if (ProgressionLoopManager.Instance != null)
        {
            dayText.text = "Day " + ProgressionLoopManager.Instance.GetCurrentDay().ToString("D3");
            moneyText.text = "$" + ProgressionLoopManager.Instance.GetMoney().ToString("D3");
            ruinedRecipesText.text = ProgressionLoopManager.Instance.GetRuinedRecipes() + " / 5";
        }
        else
        {
            dayText.text = "Day 001";
            moneyText.text = "$000";
            ruinedRecipesText.text = "0 / 5";
            Debug.LogWarning("hud waiting for progression loop manager to load from main menu...");
        }
    }

    // Call this to reset the visual timer bar when a new Day actually starts
    public void ResetDayTimer()
    {
        timeRemaining = dayDurationISeconds;
        if (timerSlider != null)
        {
            timerSlider.value = dayDurationISeconds;
        }
    }

    // --- PAUSE MENU LOGIC ---

    public void TogglePause()
    {
        if (isPaused)
        {
            ResumeGame();
        }
        else
        {
            PauseGame();
        }
    }

    public void PauseGame()
    {
        isPaused = true;
        if (pauseCanvas != null) pauseCanvas.SetActive(true);
        Time.timeScale = 0f; // Freeze physics, movement & spawns
    }

    public void ResumeGame()
    {
        isPaused = false;
        if (pauseCanvas != null) pauseCanvas.SetActive(false);
        Time.timeScale = 1f; // Resume normal speed
    }
}