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

    [Header("UI Panels")]
    [SerializeField] private GameObject pauseCanvas; 
    [SerializeField] private GameObject dayCompletePanel; 

    private bool isPaused = false;

    private void Start()
    {
        timeRemaining = dayDurationISeconds;

        if (timerSlider != null)
        {
            timerSlider.maxValue = dayDurationISeconds;
            timerSlider.value = dayDurationISeconds;
        }
        
        if (pauseCanvas != null) pauseCanvas.SetActive(false);
        if (dayCompletePanel != null) dayCompletePanel.SetActive(false);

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
        else if (timeRemaining <= 0 && dayCompletePanel != null && !dayCompletePanel.activeSelf)
        {
            dayCompletePanel.SetActive(true);
        }

        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P))
        {
            TogglePause();
        }
    }

    public void OnNextDayButtonClicked()
    {
        if (ProgressionLoopManager.Instance != null)
        {
            ProgressionLoopManager.Instance.AdvanceDay();
        }

        if (LoadingScreenManager.Instance != null)
        {
            LoadingScreenManager.Instance.InitiateLoadSequence("Scene02_GameplayGrid");
        }
        else
        {
            Debug.LogError("[GameplayHUDController] LoadingScreenManager instance not found!");
        }
    }

    public void UpdateHUDVisuals()
    {
        if (ProgressionLoopManager.Instance != null)
        {
            
            if (dayText != null) 
                dayText.text = $"Day {ProgressionLoopManager.Instance.GetCurrentDay()}";

            
            if (moneyText != null) 
                moneyText.text = ProgressionLoopManager.Instance.GetFormattedMoney();
        }
    }

    public void TogglePause()
    {
        if (isPaused) ResumeGame();
        else PauseGame();
    }

    public void PauseGame()
    {
        isPaused = true;
        if (pauseCanvas != null) pauseCanvas.SetActive(true);
        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        isPaused = false;
        if (pauseCanvas != null) pauseCanvas.SetActive(false);
        Time.timeScale = 1f;
    }
}