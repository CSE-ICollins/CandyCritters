using System.Collections;
using UnityEngine;

public class CrocodileAI : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float movementSpeed = 1.5f;
    [SerializeField] private Vector3 moveDirection = new Vector3(-1f, 0f, 0f);

    [Header("Combat Settings")]
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float attackDamage = 10f;
    [SerializeField] private float attackCooldown = 1.5f;
    [SerializeField] private float attackRange = 0.5f;
    [SerializeField] private LayerMask defenderLayer;

    [Header("Rewards & Visual Feedback")]
    [SerializeField] private int killRewardSugar = 15;
    [Tooltip("Percentage chance (0 to 100) that this enemy drops sugar upon death.")]
    [Range(0f, 100f)]
    [SerializeField] private float dropChancePercentage = 100f; 
    [Tooltip("World-space UI prefab with FloatingRewardText component")]
    [SerializeField] private GameObject floatingTextPrefab;
    [SerializeField] private float textSpawnYOffset = 1.0f;

    [Header("Audio")]
    [SerializeField] private AudioClip crocodileDeathSound;
    [Range(0f, 1f)]
    [SerializeField] private float deathSoundVolume = 0.08f; 

    [Header("Boundary Rules")]
    [SerializeField] private float boundaryLimit = -6f;

    [Header("Visual Feedback")]
    [SerializeField] private Color tintColor = new Color(1f, 0.2f, 0.2f, 1f);
    [SerializeField] private float flashDuration = 0.15f;
    
    
    [SerializeField] private GameObject confettiPrefab;
    [SerializeField] private Transform effectSpawnPoint;
    [SerializeField] private float confettiYOffset = 1.0f;
    [SerializeField] private float confettiLifetime = 1.0f;
    

    private float currentHealth;
    private float attackTimer = 0f;
    private GameObject currentTargetDefender;
    private bool isAttacking = false;

    
    private Renderer[] renderers;
    private MaterialPropertyBlock propertyBlock;
    private Coroutine flashCoroutine;

    
    private static readonly int BaseColorID = Shader.PropertyToID("_BaseColor");
    private static readonly int ColorID = Shader.PropertyToID("_Color");
    private static readonly int EmissionColorID = Shader.PropertyToID("_EmissionColor");

    private void Start()
    {
        currentHealth = maxHealth;
        moveDirection = moveDirection.normalized;

        
        renderers = GetComponentsInChildren<Renderer>();
        propertyBlock = new MaterialPropertyBlock();
    }

    private void Update()
    {
        if (attackTimer > 0f)
        {
            attackTimer -= Time.deltaTime;
        }

        ScanForDefenders();

        if (isAttacking)
        {
            PerformAttack();
        }
        else
        {
            MoveEnemy();
        }

        CheckBoundaryCross();
    }

    private void MoveEnemy()
    {
        transform.Translate(moveDirection * movementSpeed * Time.deltaTime, Space.World);
    }

    private void ScanForDefenders()
    {
        RaycastHit hit;
        Debug.DrawRay(transform.position, moveDirection * attackRange, Color.red);

        if (Physics.Raycast(transform.position, moveDirection, out hit, attackRange, defenderLayer))
        {
            currentTargetDefender = hit.collider.gameObject;
            isAttacking = true;
        }
        else
        {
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

        if (attackTimer <= 0f)
        {
            Defender defenderComponent = currentTargetDefender.GetComponent<Defender>();
            if (defenderComponent != null)
            {
                defenderComponent.TakeDamage((int)attackDamage);
            }

            attackTimer = attackCooldown;
        }
    }

    private void CheckBoundaryCross()
    {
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
            LevelProgressManager progressManager = Object.FindAnyObjectByType<LevelProgressManager>();
            if (progressManager != null)
            {
                progressManager.AddRuinedRecipe();
            }

            Die(wasDefeatedByPlayer: false);
        }
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;
        Debug.Log($"[Crocodile] Hit! Remaining health: {currentHealth}");

        if (flashCoroutine != null) StopCoroutine(flashCoroutine);
        flashCoroutine = StartCoroutine(FlashRedTint());

        if (currentHealth <= 0f)
        {
            Die(wasDefeatedByPlayer: true);
        }
    }

    private IEnumerator FlashRedTint()
    {
        
        propertyBlock.SetColor(BaseColorID, tintColor);
        propertyBlock.SetColor(ColorID, tintColor);
        propertyBlock.SetColor(EmissionColorID, Color.red * 2f); 

        for (int i = 0; i < renderers.Length; i++)
        {
            renderers[i].SetPropertyBlock(propertyBlock);
        }

        yield return new WaitForSeconds(flashDuration);

        
        propertyBlock.Clear();
        for (int i = 0; i < renderers.Length; i++)
        {
            renderers[i].SetPropertyBlock(propertyBlock);
        }
    }

    private void Die(bool wasDefeatedByPlayer)
    {
        if (WaveManager.Instance != null)
        {
            WaveManager.Instance.RegisterEnemyDeath(gameObject);
        }

        if (wasDefeatedByPlayer)
        {
            
            float roll = Random.Range(0f, 100f);

            if (roll <= dropChancePercentage)
            {
                
                LevelProgressManager progressManager = Object.FindAnyObjectByType<LevelProgressManager>();
                if (progressManager != null)
                {
                    progressManager.AdjustSugarBalance(killRewardSugar);
                }

                
                if (floatingTextPrefab != null)
                {
                    Vector3 spawnPos = transform.position + Vector3.up * textSpawnYOffset;
                    spawnPos.x += Random.Range(-0.2f, 0.2f); 

                    GameObject textInstance = Instantiate(floatingTextPrefab, spawnPos, Quaternion.identity);
                    if (textInstance.TryGetComponent<FloatingRewardText>(out var rewardText))
                    {
                        rewardText.Setup(killRewardSugar);
                    }
                }
            }

            
            if (SoundFXManager.Instance != null && crocodileDeathSound != null)
            {
                SoundFXManager.Instance.PlaySoundFXClip(crocodileDeathSound, transform, deathSoundVolume);
            }
            
            
            if (confettiPrefab != null)
            {
                Vector3 spawnPosition = (effectSpawnPoint != null) 
                    ? effectSpawnPoint.position 
                    : transform.position + Vector3.up * confettiYOffset;

                GameObject confettiInstance = Instantiate(confettiPrefab, spawnPosition, Quaternion.identity);

                Animator confettiAnim = confettiInstance.GetComponent<Animator>();
                if (confettiAnim != null)
                {
                    confettiAnim.Play(0, -1, 0f);
                }

                Destroy(confettiInstance, confettiLifetime);
            }
        }

        Destroy(gameObject);
    }
}