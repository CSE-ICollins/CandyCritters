using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IDamageable
{
    void TakeDamage(float damage);
}

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(BoxCollider))]
public class BowlingIsopodAI : MonoBehaviour, IDamageable
{
    [Header("Health Settings")]
    [SerializeField] private float maxHealth = 100f;
    private float currentHealth;

    [Header("Damage Visual Feedback")]
    [Tooltip("Color to flash when receiving damage")]
    [SerializeField] private Color damageFlashColor = Color.red;
    [Tooltip("How long the damage flash lasts in seconds")]
    [SerializeField] private float flashDuration = 0.15f;

    [Header("Rolling & Movement Settings")]
    [Tooltip("Initial high-speed velocity rolling down the lane")]
    [SerializeField] private float initialSpeed = 8f;

    [Tooltip("How much speed is retained after hitting a defender (e.g., 0.6 = 60% speed remaining)")]
    [Range(0.1f, 0.9f)]
    [SerializeField] private float speedMultiplierOnImpact = 0.6f;

    [Tooltip("Minimum speed threshold before the Isopod comes to a complete stop")]
    [SerializeField] private float minimumSpeed = 1.5f;

    [Header("Spawn Position Adjustment")]
    [Tooltip("Specific Y-offset to override WaveManager spawn height (e.g., -0.5f to lower, +0.5f to raise)")]
    [SerializeField] private float spawnYOffset = 0f;

    [Header("Boundary Check")]
    [Tooltip("Enable position-based fallback checking like CrocodileAI")]
    [SerializeField] private bool useBoundaryXCheck = true;
    [SerializeField] private float boundaryLimitX = -6f;

    [Header("Impact & Stun Settings")]
    [Tooltip("Duration in seconds that the hit defender will be stunned")]
    [SerializeField] private float stunDuration = 3f;

    [Tooltip("Maximum number of defenders this Isopod can stun before losing momentum")]
    [SerializeField] private int maxStunTargets = 3;

    [Header("Child Mesh & Spin FX")]
    [Tooltip("Drag the child mesh container with SpinChildMesh attached here (optional)")]
    [SerializeField] private SpinChildMesh spinMeshScript;

    [Tooltip("Optional status FX prefab to spawn on the defender when stunned")]
    [SerializeField] private GameObject stunStatusFXCluster;

    [Header("Confetti Effects")]
    [Tooltip("Drag your confetti/sprinkle explosion prefab here")]
    [SerializeField] private GameObject confettiPrefab;

    [Tooltip("Optional child transform specifying where confetti should explode from")]
    [SerializeField] private Transform effectSpawnPoint;

    [Tooltip("Fallback vertical height offset if no effectSpawnPoint is assigned")]
    [SerializeField] private float confettiYOffset = 1.0f;


    [Header("Audio")]
    [SerializeField] private AudioClip crocodileDeathSound;
    [Range(0f, 1f)]
    [SerializeField] private float deathSoundVolume = 0.08f; 


    private Rigidbody rb;
    private BoxCollider boxCollider;
    private float currentSpeed;
    private int targetsStunnedCount = 0;
    private bool isDead = false;

    
    private List<Renderer> renderers = new List<Renderer>();
    private Dictionary<Material, Color> originalColors = new Dictionary<Material, Color>();
    private Coroutine flashCoroutine;

    private void Awake()
    {
        
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        rb.isKinematic = true;
        rb.constraints = RigidbodyConstraints.FreezeAll;

        boxCollider = GetComponent<BoxCollider>();
        boxCollider.isTrigger = true;

        
        renderers.AddRange(GetComponentsInChildren<Renderer>());

        foreach (Renderer rend in renderers)
        {
            foreach (Material mat in rend.materials)
            {
                if (!originalColors.ContainsKey(mat))
                {
                    Color defaultColor = mat.HasProperty("_BaseColor") ? mat.GetColor("_BaseColor") : mat.color;
                    originalColors.Add(mat, defaultColor);
                }
            }
        }

        
        if (spinMeshScript == null)
        {
            spinMeshScript = GetComponentInChildren<SpinChildMesh>();
        }
    }

    private void Start()
    {
        currentHealth = maxHealth;
        currentSpeed = initialSpeed;

        
        if (spawnYOffset != 0f)
        {
            Vector3 pos = transform.position;
            pos.y += spawnYOffset;
            transform.position = pos;
        }
    }

    private void Update()
    {
        if (isDead) return;

        
        if (currentSpeed > 0f)
        {
            transform.Translate(Vector3.left * currentSpeed * Time.deltaTime, Space.World);
        }

        
        if (useBoundaryXCheck && transform.position.x <= boundaryLimitX)
        {
            ReachTargetBounds();
        }
    }

    public void TakeDamage(float damageAmount)
    {
        if (isDead) return;

        currentHealth -= damageAmount;
        Debug.Log($"[BowlingIsopod] Took {damageAmount} damage! Current HP: {currentHealth}/{maxHealth}");

        TriggerDamageFlash();

        if (currentHealth <= 0f)
        {
            Die();
        }
    }

    private void TriggerDamageFlash()
    {
        if (renderers.Count == 0) return;

        if (flashCoroutine != null) StopCoroutine(flashCoroutine);
        flashCoroutine = StartCoroutine(FlashDamageRoutine());
    }

    private IEnumerator FlashDamageRoutine()
    {
        SetAllMaterialsColor(damageFlashColor);
        yield return new WaitForSeconds(flashDuration);
        ResetAllMaterialsColor();
    }

    private void SetAllMaterialsColor(Color color)
    {
        foreach (Renderer rend in renderers)
        {
            foreach (Material mat in rend.materials)
            {
                if (mat.HasProperty("_BaseColor"))
                    mat.SetColor("_BaseColor", color);
                else
                    mat.color = color;
            }
        }
    }

    private void ResetAllMaterialsColor()
    {
        foreach (Renderer rend in renderers)
        {
            foreach (Material mat in rend.materials)
            {
                if (originalColors.TryGetValue(mat, out Color origColor))
                {
                    if (mat.HasProperty("_BaseColor"))
                        mat.SetColor("_BaseColor", origColor);
                    else
                        mat.color = origColor;
                }
            }
        }
    }

    private void Die()
    {
        if (isDead) return;
        isDead = true;

        currentSpeed = 0f;

        
        if (spinMeshScript != null)
        {
            spinMeshScript.enabled = false;
        }

        if (WaveManager.Instance != null)
        {
            WaveManager.Instance.RegisterEnemyDeath(gameObject);
        }

        LevelProgressManager progressManager = Object.FindAnyObjectByType<LevelProgressManager>();
        if (progressManager != null)
        {
            progressManager.AdjustSugarBalance(15);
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

            Destroy(confettiInstance, 1.0f);
        }

        Destroy(gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isDead) return;

        
        if (other.CompareTag("TargetBounds") || other.name.Contains("TargetBounds"))
        {
            ReachTargetBounds();
            return;
        }

        
        if (targetsStunnedCount < maxStunTargets)
        {
            Defender defender = other.GetComponent<Defender>();
            if (defender != null)
            {
                StunDefender(defender);
                HandleImpactMomentum();
                return;
            }
        }

        
        Projectile projectile = other.GetComponentInParent<Projectile>();
        if (projectile != null || other.CompareTag("Projectile") || other.name.Contains("Projectile") || other.name.Contains("Pea"))
        {
            TakeDamage(25f); 
            Destroy(other.gameObject);
        }
    }

    private void ReachTargetBounds()
    {
        if (isDead) return;
        isDead = true;

        Debug.Log("[BowlingIsopod] Reached Target Bounds!");

        if (WaveManager.Instance != null)
        {
            WaveManager.Instance.RegisterEnemyDeath(gameObject);
        }

        LevelProgressManager progressManager = Object.FindAnyObjectByType<LevelProgressManager>();
        if (progressManager != null)
        {
            progressManager.AddRuinedRecipe();
        }

        Destroy(gameObject);
    }

    private void StunDefender(Defender defender)
    {
        defender.ApplyStun(stunDuration);

        if (stunStatusFXCluster != null)
        {
            Instantiate(stunStatusFXCluster, defender.transform.position, Quaternion.identity, defender.transform);
        }

        targetsStunnedCount++;
    }

    private void HandleImpactMomentum()
    {
        currentSpeed *= speedMultiplierOnImpact;

        if (targetsStunnedCount >= maxStunTargets || currentSpeed < minimumSpeed)
        {
            currentSpeed = 0f;

            if (spinMeshScript != null)
            {
                spinMeshScript.enabled = false;
            }

            Destroy(gameObject, 0.3f);
        }
    }
}