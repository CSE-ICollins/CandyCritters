using UnityEngine;
using UnityEngine.SceneManagement;

public class ProgressionLoopManager : MonoBehaviour
{
    public static ProgressionLoopManager Instance { get; private set; }

    [Header("Persistent Economy Data")]
    [SerializeField] private int currentMoney = 0;

    [Header("Persistent Score Data")]
    [SerializeField] private int totalScore = 0;

    [Header("Match Progression Variables")]
    [SerializeField] private int currentDayIndex = 1;
    [SerializeField] private int ruinedRecipesCounter = 0;

    private const int MAX_RUINED_RECIPES = 20;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            LoadProgress();
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
        }
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        LoadProgress();
    }

    #region Save & Load System
    public void LoadProgress()
    {
        currentMoney = PlayerPrefs.GetInt("SavedSugarBalance", 50);
        totalScore = PlayerPrefs.GetInt("SavedTotalScore", 0);
        currentDayIndex = PlayerPrefs.GetInt("SavedCurrentDay", 1);
    }

    public void SaveProgress()
    {
        PlayerPrefs.SetInt("SavedSugarBalance", currentMoney);
        PlayerPrefs.SetInt("SavedTotalScore", totalScore);
        PlayerPrefs.SetInt("SavedCurrentDay", currentDayIndex);
        PlayerPrefs.Save();
    }

    public void ResetProgress()
    {
        PlayerPrefs.DeleteKey("SavedSugarBalance");
        PlayerPrefs.DeleteKey("SavedTotalScore");
        PlayerPrefs.DeleteKey("SavedCurrentDay");
        
        currentMoney = 50; 
        totalScore = 0;
        currentDayIndex = 1;
        ruinedRecipesCounter = 0;

        SaveProgress();
    }
    #endregion

    #region Score Management
    public int GetTotalScore() => totalScore;

    public void AddScore(int roundScore)
    {
        totalScore += roundScore;
        PlayerPrefs.SetInt("SavedTotalScore", totalScore);
        PlayerPrefs.Save();
        Debug.Log($"Score added: {roundScore} | New Total Score: {totalScore}");
    }
    #endregion

    #region Economy Management
    public int GetMoney()
    {
        currentMoney = PlayerPrefs.GetInt("SavedSugarBalance", currentMoney);
        return currentMoney;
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

    
    public string GetFormattedMoney()
    {
        return FormatAmount(GetMoney());
    }

    public void SetMoney(int amount)
    {
        currentMoney = amount;
        PlayerPrefs.SetInt("SavedSugarBalance", currentMoney);
        PlayerPrefs.Save();
    }

    public void AddMoney(int amount)
    {
        currentMoney = GetMoney() + amount;
        PlayerPrefs.SetInt("SavedSugarBalance", currentMoney);
        PlayerPrefs.Save();
        Debug.Log($"Money updated: {FormatAmount(currentMoney)}");
    }

    public bool TrySpendMoney(int amount)
    {
        currentMoney = GetMoney();
        if (currentMoney >= amount)
        {
            currentMoney -= amount;
            PlayerPrefs.SetInt("SavedSugarBalance", currentMoney);
            PlayerPrefs.Save();
            Debug.Log($"Spent {FormatAmount(amount)}. Remaining money: {FormatAmount(currentMoney)}");
            return true;
        }
        return false;
    }
    #endregion

    #region Day Progression
    public int GetCurrentDay()
    {
        currentDayIndex = PlayerPrefs.GetInt("SavedCurrentDay", currentDayIndex);
        return currentDayIndex;
    }

    public void AdvanceDay()
    {
        currentDayIndex = GetCurrentDay() + 1;
        PlayerPrefs.SetInt("SavedCurrentDay", currentDayIndex);
        PlayerPrefs.Save();
        Debug.Log($"[ProgressionLoopManager] Advanced to Day {currentDayIndex}!");
    }

    public int GetRuinedRecipes() => ruinedRecipesCounter;

    public void TrackRuinedRecipe()
    {
        ruinedRecipesCounter++;
        Debug.Log($"A ruined recipe! Total ruined recipes: {ruinedRecipesCounter}/{MAX_RUINED_RECIPES}");

        if (ruinedRecipesCounter >= MAX_RUINED_RECIPES)
        {
            TriggerGameOver();
        }
    }

    private void TriggerGameOver()
    {
        Debug.Log("The shop has been forced to close down! Game Over!");
    }
    #endregion
}