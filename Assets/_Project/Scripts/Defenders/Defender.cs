using UnityEngine;

public class Defender : MonoBehaviour
{
    public enum DefenderType { Attacker, Generator, Blocker }

    [Header("Defender Configuration")]
    [SerializeField] private string unitName = "Sugarcane";
    [SerializeField] private DefenderType unitType = DefenderType.Generator;
    [SerializeField] private int health = 100;

    [Header("Generator Settings")]
    [Tooltip("How much sugar is generated per interval")]
    [SerializeField] private int sugarProductionAmount = 25;
    [Tooltip("Seconds between sugar generations")]
    [SerializeField] private float productionInterval = 10f;

    public int AssignedRow { get; private set; }
    public int AssignedColumn { get; private set; }
    
    private float productionTimer;

    public void SetupPlacement(int row, int col)
    {
        AssignedRow = row;
        AssignedColumn = col;
        productionTimer = productionInterval; // Initialize the timer
        Debug.Log($"{unitName} placed safely at Row: {row}, Column: {col}!");
    }

    private void Update()
    {
        // If this unit is a generator, handle its resource generation loop over time
        if (unitType == DefenderType.Generator)
        {
            productionTimer -= Time.deltaTime;
            if (productionTimer <= 0f)
            {
                GenerateSugar();
                productionTimer = productionInterval; // Reset timer
            }
        }
    }

    private void GenerateSugar()
    {
        Debug.Log($"{unitName} generated +{sugarProductionAmount} Sugar!");
        
        // --- FIXED: Talk directly to your level manager to add sugar currency ---
        LevelProgressManager progressManager = Object.FindAnyObjectByType<LevelProgressManager>();
        if (progressManager != null)
        {
            progressManager.AdjustSugarBalance(sugarProductionAmount);
        }
        else
        {
            Debug.LogWarning($"[Defender] {unitName} generated sugar, but no LevelProgressManager was found in the scene to deposit it!");
        }
    }

    public void TakeDamage(int amount)
    {
        health -= amount;
        Debug.Log($"{unitName} took damage! Remaining Health: {health}");

        if (health <= 0)
        {
            // Clear the grid space before getting destroyed so players can place new units here!
            if (GridManager.Instance != null)
            {
                GridNode node = GridManager.Instance.GetNode(AssignedRow, AssignedColumn);
                if (node != null)
                {
                    node.isOccupied = false;
                    node.occupant = null;
                }
            }

            Destroy(gameObject);
        }
    }
}