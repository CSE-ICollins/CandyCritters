using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(SphereCollider))]
public class BowlingIsopodAI : MonoBehaviour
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

    [Header("Impact & Stun Settings")]
    [Tooltip("Duration in seconds that the hit defender will be stunned")]
    [SerializeField] private float stunDuration = 3f;

    [Tooltip("Maximum number of defenders this Isopod can stun before losing momentum")]
    [SerializeField] private int maxStunTargets = 3;

    [Header("Visual Effects & Animation")]
    [Tooltip("Drag the child mesh container here to handle visual rolling")]
    [SerializeField] private Transform visualMeshContainer;

    [Tooltip("Multiplier to control how fast the model visually spins")]
    [SerializeField] private float rollRotationMultiplier = 360f;

    [Tooltip("Optional status FX prefab to spawn on the defender when stunned")]
    [SerializeField] private GameObject stunStatusFXCluster;

    private Rigidbody rb;
    private float currentSpeed;
    private int targetsStunnedCount = 0;
    private bool isDead = false;

    // 3D Visual Tint components
    private List<Renderer> renderers = new List<Renderer>();
    private Dictionary<Material, Color> originalColors = new Dictionary<Material, Color>();
    private Coroutine flashCoroutine;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        rb.constraints = RigidbodyConstraints.FreezeRotation;

        // Grab ALL renderers from the visual container or root transform
        Transform searchRoot = visualMeshContainer != null ? visualMeshContainer : transform;
        renderers.AddRange(searchRoot.GetComponentsInChildren<Renderer>());

        // Cache base colors for both URP and Standard shaders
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

    private void Start()
    {
        currentHealth = maxHealth;
        currentSpeed = initialSpeed;
        
        rb.linearVelocity = Vector3.left * currentSpeed;
    }

    private void Update()
    {
        if (visualMeshContainer != null && currentSpeed > 0f)
        {
            float rotationAmount = currentSpeed * rollRotationMultiplier * Time.deltaTime;
            visualMeshContainer.Rotate(Vector3.forward * rotationAmount, Space.Self);
        }
    }

    private void FixedUpdate()
    {
        if (currentSpeed > 0f && !isDead)
        {
            rb.linearVelocity = new Vector3(-currentSpeed, rb.linearVelocity.y, 0f);
        }
    }

    public void TakeDamage(float damageAmount)
    {
        if (isDead) return;

        currentHealth -= damageAmount;
        Debug.Log($"[BowlingIsopod] Took {damageAmount} damage! Current HP: {currentHealth}/{maxHealth}");

        // Trigger flash across all sub-meshes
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
        rb.linearVelocity = Vector3.zero;

        Destroy(gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isDead) return;

        if (other.CompareTag("TargetBounds") || other.name.Contains("TargetBounds"))
        {
            ReachTargetBounds(other.gameObject);
            return;
        }

        if (targetsStunnedCount >= maxStunTargets) return;

        Defender defender = other.GetComponent<Defender>();
        if (defender != null)
        {
            StunDefender(defender);
            HandleImpactMomentum();
        }
    }

    private void ReachTargetBounds(GameObject targetBoundsObj)
    {
        Debug.Log("[BowlingIsopod] Reached the Target Bounds! Lowering Ruined Recipe Counter.");

        targetBoundsObj.SendMessage("LowerRecipeCounter", SendMessageOptions.DontRequireReceiver);

        Destroy(gameObject);
    }

    private void StunDefender(Defender defender)
    {
        // Directly call the method on Defender to trigger stun state and yellow/stun tint
        defender.ApplyStun(stunDuration);

        if (stunStatusFXCluster != null)
        {
            Instantiate(stunStatusFXCluster, defender.transform.position, Quaternion.identity, defender.transform);
        }

        targetsStunnedCount++;
        Debug.Log($"[BowlingIsopod] Stunned defender ({defender.gameObject.name}). Targets hit: {targetsStunnedCount}/{maxStunTargets}");
    }

    private void HandleImpactMomentum()
    {
        currentSpeed *= speedMultiplierOnImpact;

        if (targetsStunnedCount >= maxStunTargets || currentSpeed < minimumSpeed)
        {
            currentSpeed = 0f;
            rb.linearVelocity = Vector3.zero;
            
            Debug.Log("[BowlingIsopod] Lost momentum after maximum impacts!");
            
            Destroy(gameObject, 0.5f);
        }
    }
}