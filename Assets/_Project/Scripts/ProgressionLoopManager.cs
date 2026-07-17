using UnityEngine;

public class ProgressionLoopManager : MonoBehaviour
{
    public static ProgressionLoopManager Instance { get; private set; }

    [Header("Persistent Economy Data")]
    [SerializeField] private int currentMoney = 0;

    [Header("Match Progression Variables")]
    [SerializeField] private int currentDayIndex = 1;
    [SerializeField] private int ruinedRecipesCounter = 0;

    private const int MAX_RUINED_RECIPES = 20;
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject.transform.root.gameObject);
            Debug.Log("ProgressionLoopManager: safely initialized as singleton instance and marked to persist across scene loads.");
        }
        else if (Instance != this)
        {
            Debug.LogWarning("ProgressionLoopManager: duplicate instance detected. Destroying this instance to maintain singleton integrity.");
        
            Destroy(this);
        }

    }

    public int GetMoney() => currentMoney;

    public void AddMoney(int amount)
    {
        currentMoney += amount;
        Debug.Log($"Money updated: ${currentMoney}");
    }

    public bool TrySpendMoney(int amount)
    {
        if (currentMoney >= amount)
        {
            currentMoney -= amount;
            Debug.Log($"Spend ${amount}. Remaining money: ${currentMoney}");
            return true;
        }
        return false; //cant afford it
    }

    public int GetCurrentDay() => currentDayIndex;
    public void AdvanceDay() => currentDayIndex++;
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
        //this will link up to lose screen canvas transition later
    }
}
