using UnityEngine;

public class GummyBatAI : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float movementSpeed = 1.5f;
    
    [Tooltip("Set X to -1 to move Right-to-Left. Set X to 1 to move Left-to-Right.")]
    [SerializeField] private Vector3 moveDirection = new Vector3(-1f, 0f, 0f);

    [Header("Combat Settings")]
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float attackDamage = 10f;
    [SerializeField] private float attackCooldown = 1.5f;
    
    [Tooltip("How far in front of itself the cube looks for sugarcane. Since the cube is scale 25, 1.5f to 2.0f works best!")]
    [SerializeField] private float attackRange = 0.5f;
    [SerializeField] private LayerMask defenderLayer;

    [Header("Boundary Rules")]
    [Tooltip("The world X coordinate where the enemy crosses the line to damage your base.")]
    [SerializeField] private float boundaryLimit = -6f;

    private float currentHealth;
    private float attackTimer = 0f;
    private GameObject currentTargetDefender;
    private bool isAttacking = false;

    private void Start()
    {
        currentHealth = maxHealth;
        
        // Normalize the movement direction vector just in case
        moveDirection = moveDirection.normalized;
    }

    private void Update()
    {
        // 1. Always track our reload attack timer
        if (attackTimer > 0f)
        {
            attackTimer -= Time.deltaTime;
        }

        // 2. Scan the lane directly in front of us for placed defenders
        ScanForDefenders();

        if (isAttacking)
        {
            PerformAttack();
        }
        else
        {
            MoveEnemy();
        }

        // 3. Check if we reached the end of the board
        CheckBoundaryCross();
    }

    private void MoveEnemy()
    {
        // Moves the cube along world coordinates using our custom direction vector
        transform.Translate(moveDirection * movementSpeed * Time.deltaTime, Space.World);
    }

    private void ScanForDefenders()
    {
        RaycastHit hit;
        
        // Draws a physical colored line in the Scene view so you can see where the cube is looking
        Debug.DrawRay(transform.position, moveDirection * attackRange, Color.red);

        // Casts a raycast in our exact movement direction to detect sugarcane
        if (Physics.Raycast(transform.position, moveDirection, out hit, attackRange, defenderLayer))
        {
            // We found a defender! Stop moving and lock onto target
            currentTargetDefender = hit.collider.gameObject;
            isAttacking = true;
        }
        else
        {
            // Clear target if the lane becomes empty again (sugarcane died)
            currentTargetDefender = null;
            isAttacking = false;
        }
    }

    private void PerformAttack()
    {
        if (currentTargetDefender == null)
        {
            isAttacking = false;
            return;
        }

        // Check if our attack cooldown is complete
        if (attackTimer <= 0f)
        {
            Debug.Log($"[GummyBat] Attacks defender {currentTargetDefender.name} for {attackDamage} damage!");

            // Grab the Defender component from the sugarcane
            Defender defenderComponent = currentTargetDefender.GetComponent<Defender>();
            if (defenderComponent != null)
            {
                // Damage the defender
                defenderComponent.TakeDamage((int)attackDamage);
            }

            // Reset the attack timer
            attackTimer = attackCooldown;
        }
    }

    private void CheckBoundaryCross()
    {
        // Checks if the cube went past our target boundary X limit
        // (Handles both moving left/negative X or right/positive X)
        bool breached = false;
        if (moveDirection.x < 0 && transform.position.x <= boundaryLimit)
        {
            breached = true;
        }
        else if (moveDirection.x > 0 && transform.position.x >= boundaryLimit)
        {
            breached = true;
        }

        if (breached)
        {
            Debug.LogWarning("[GummyBat] Breached the kitchen defense grid! Recipe ruined!");

            // Trigger recipe strike in our progression manager
            LevelProgressManager progressManager = Object.FindAnyObjectByType<LevelProgressManager>();
            if (progressManager != null)
            {
                progressManager.AddRuinedRecipe();
            }

            // Unregister from the wave list and destroy itself
            Die(wasDefeatedByPlayer: false);
        }
    }

    // --- HEALTH PIPELINE ---
    public void TakeDamage(float amount)
    {
        currentHealth -= amount;
        Debug.Log($"[GummyBat] Hit! Remaining health: {currentHealth}");

        if (currentHealth <= 0f)
        {
            Die(wasDefeatedByPlayer: true);
        }
    }

    private void Die(bool wasDefeatedByPlayer)
    {
        // Tell the WaveManager we are dead so it can clean up tracking counts
        if (WaveManager.Instance != null)
        {
            WaveManager.Instance.RegisterEnemyDeath(gameObject);
        }

        if (wasDefeatedByPlayer)
        {
            // Give the player sugar currency
            LevelProgressManager progressManager = Object.FindAnyObjectByType<LevelProgressManager>();
            if (progressManager != null)
            {
                progressManager.AdjustSugarBalance(15); // +15 Sugar on defeat
            }
        }

        Destroy(gameObject);
    }
}