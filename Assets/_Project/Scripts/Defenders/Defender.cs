using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Defender : MonoBehaviour
{
    public enum DefenderType { Attacker, Generator, Blocker }

    [Header("Defender Configuration")]
    [SerializeField] private string unitName = "Sugarcane";
    [SerializeField] private DefenderType unitType = DefenderType.Generator;
    [SerializeField] private int health = 100;

    [Header("Visual Feedback Settings")]
    [Tooltip("Color to flash when taking damage")]
    [SerializeField] private Color damageColor = Color.red;
    [Tooltip("How long the red damage tint lasts in seconds")]
    [SerializeField] private float damageFlashDuration = 0.15f;
    
    [Tooltip("Color tint while stunned/dizzy (e.g., Yellow or Cyan)")]
    [SerializeField] private Color stunColor = Color.yellow;

    [Header("Generator Settings")]
    [Tooltip("How much sugar is generated per interval")]
    [SerializeField] private int sugarProductionAmount = 25;
    [Tooltip("Seconds between sugar generations")]
    [SerializeField] private float productionInterval = 10f;

    [Header("Attacker Settings")]
    [Tooltip("Prefab for the projectile to spawn")]
    [SerializeField] private GameObject projectilePrefab;
    [Tooltip("Empty child object where the projectile spawns")]
    [SerializeField] private Transform firePoint;
    [Tooltip("Seconds between shots")]
    [SerializeField] private float attackInterval = 1.5f;
    [Tooltip("How far down the lane this unit checks for enemies")]
    [SerializeField] private float attackRange = 10f;
    [Tooltip("Set this to the 'Enemy' layer in the Inspector")]
    [SerializeField] private LayerMask enemyLayer;
    
    
    [Tooltip("Audio clip to play when this defender shoots a projectile")]
    [SerializeField] private AudioClip shootSound;
    [Range(0f, 1f)]
    [SerializeField] private float shootVolume = 0.5f;

    public int AssignedRow { get; private set; }
    public int AssignedColumn { get; private set; }
    
    private float timer;
    private bool IsStunned = false;

  
    private Animator anim;

  
    private List<Renderer> renderers = new List<Renderer>();
    private Dictionary<Material, Color> originalColors = new Dictionary<Material, Color>();
    private Coroutine flashCoroutine;
    private Coroutine stunCoroutine;

    private void Awake()
    {
        anim = GetComponentInChildren<Animator>();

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
    }

    public void SetupPlacement(int row, int col)
    {
        AssignedRow = row;
        AssignedColumn = col;
        
        timer = (unitType == DefenderType.Generator) ? productionInterval : attackInterval;
        
        Debug.Log($"{unitName} placed safely at Row: {row}, Column: {col}!");
    }

    private void Update()
    {
        if (IsStunned) return;

        timer -= Time.deltaTime;

        if (unitType == DefenderType.Generator)
        {
            if (timer <= 0f)
            {
                GenerateSugar();
                timer = productionInterval;
            }
        }
        else if (unitType == DefenderType.Attacker)
        {
            if (IsEnemyInLane())
            {
                if (timer <= 0f)
                {
                    Shoot();
                    timer = attackInterval;
                }
            }
        }
    }

    public void ApplyStun(float duration)
    {
        if (stunCoroutine != null) StopCoroutine(stunCoroutine);
        stunCoroutine = StartCoroutine(StunRoutine(duration));
    }

    private IEnumerator StunRoutine(float duration)
    {
        IsStunned = true;

        if (anim != null)
        {
            anim.SetBool("IsStunned", true);
        }

        SetAllMaterialsColor(stunColor);

        yield return new WaitForSeconds(duration);

        ResetAllMaterialsColor();
        IsStunned = false;

        if (anim != null)
        {
            anim.SetBool("IsStunned", false);
        }
    }

    public void TakeDamage(int amount)
    {
        health -= amount;
        Debug.Log($"{unitName} took damage! Remaining Health: {health}");

        if (!IsStunned)
        {
            TriggerDamageFlash();
        }

        if (health <= 0)
        {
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

    private void TriggerDamageFlash()
    {
        if (renderers.Count == 0) return;

        if (flashCoroutine != null) StopCoroutine(flashCoroutine);
        flashCoroutine = StartCoroutine(DamageFlashRoutine());
    }

    private IEnumerator DamageFlashRoutine()
    {
        SetAllMaterialsColor(damageColor);
        yield return new WaitForSeconds(damageFlashDuration);
        
        if (!IsStunned)
            ResetAllMaterialsColor();
        else
            SetAllMaterialsColor(stunColor);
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

    private bool IsEnemyInLane()
    {
        if (firePoint == null) return false;
        return Physics.Raycast(firePoint.position, firePoint.forward, attackRange, enemyLayer);
    }

    private void Shoot()
    {
        if (anim != null)
        {
            Debug.Log($"[Shooter] Attempting to trigger shoot on: {anim}");
            anim.SetTrigger("Shoot");
        }
        else
        {
            Debug.Log($"[Defender] {unitName} has no Animator component to trigger shooting animation!");
        }

        if (projectilePrefab != null && firePoint != null)
        {
            Instantiate(projectilePrefab, firePoint.position, firePoint.rotation);
            if (anim != null) anim.Play("Shooting", 0, 0f);

            
            if (SoundFXManager.Instance != null && shootSound != null)
            {
                SoundFXManager.Instance.PlaySoundFXClip(shootSound, transform, shootVolume);
            }
        }
        else
        {
            Debug.LogWarning($"[Defender] {unitName} is missing a Projectile Prefab or FirePoint reference!");
        }
    }

    private void GenerateSugar()
    {
        Debug.Log($"{unitName} generated +{sugarProductionAmount} Sugar!");
        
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

    private void OnDrawGizmosSelected()
    {
        if (firePoint != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawRay(firePoint.position, firePoint.forward * attackRange);
        }
    }
}