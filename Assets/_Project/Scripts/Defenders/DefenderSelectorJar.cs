using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro; 

public class DefenderSelectorJar : MonoBehaviour
{
    [Header("Defender Configuration")]
    [Tooltip("The actual sugarcane prefab asset we want this jar to select")]
    [SerializeField] private GameObject defenderPrefab;
    
    [Tooltip("The cost of this defender (e.g., 150)")]
    [SerializeField] private int defenderCost = 150;

    [Header("Cooldown Settings")]
    [Tooltip("How long (in seconds) before this defender can be selected again after placement")]
    [SerializeField] private float cooldownDuration = 5.0f;

    [Tooltip("Color of the glass while charging on cooldown")]
    [SerializeField] private Color cooldownColor = new Color(0.2f, 0.2f, 0.2f, 0.8f); 

    [Header("Audio Settings")]
    [Tooltip("Sound played when the jar finishes its cooldown")]
    [SerializeField] private AudioClip cooldownReadySound;
    [Range(0f, 1f)]
    [SerializeField] private float soundVolume = 1.0f;

    [Header("Visual Highlight")]
    [Tooltip("Drag the MeshRenderer of the jar here")]
    [SerializeField] private MeshRenderer jarMeshRenderer;
    
    [Tooltip("The index of the Glass material in your MeshRenderer's Materials array (0, 1, 2, etc.)")]
    [SerializeField] private int glassMaterialIndex = 1; 
    
    [SerializeField] private Color selectedColor = Color.yellow;
    [SerializeField] private Color errorColor = Color.red;
    [SerializeField] private float flashDuration = 0.25f;

    [Header("Insufficient Funds & Cooldown UI Pop-up")]
    [Tooltip("Drag your floating text prefab here (same one used for enemy/sugar drops)")]
    [SerializeField] private GameObject floatingTextPrefab;
    
    [Tooltip("Vertical offset above the jar where the text pop-up should spawn")]
    [SerializeField] private Vector3 textOffset = new Vector3(0f, 2.5f, 0f); 

    private Color originalColor;
    private Camera mainCamera;
    private Coroutine flashCoroutine;
    private bool isSelected = false;

    private bool isOnCooldown = false;
    private float cooldownTimer = 0f;

    private void OnEnable()
    {
        PlacementManager.OnDefenderPlaced += HandleDefenderPlaced;
    }

    private void OnDisable()
    {
        PlacementManager.OnDefenderPlaced -= HandleDefenderPlaced;
    }

    private void Start()
    {
        mainCamera = Camera.main;

        if (jarMeshRenderer != null && jarMeshRenderer.materials.Length > glassMaterialIndex)
        {
            Material glassMat = jarMeshRenderer.materials[glassMaterialIndex];
            originalColor = glassMat.HasProperty("_BaseColor") ? glassMat.GetColor("_BaseColor") : glassMat.color;
        }
    }

    private void Update()
    {
        if (isOnCooldown)
        {
            cooldownTimer -= Time.deltaTime;

            if (cooldownTimer <= 0f)
            {
                cooldownTimer = 0f;
                isOnCooldown = false;
                SetGlassColor(originalColor);

               
                if (SoundFXManager.Instance != null && cooldownReadySound != null)
                {
                    SoundFXManager.Instance.PlaySoundFXClip(cooldownReadySound, transform, soundVolume);
                }

                Debug.Log($"[SelectorJar] {defenderPrefab.name} is off cooldown!");
            }
            else
            {
                float progress = 1f - (cooldownTimer / cooldownDuration);
                Color currentColor = Color.Lerp(cooldownColor, originalColor, progress);
                SetGlassColor(currentColor);
            }
        }

        if (Pointer.current != null && Pointer.current.press.wasPressedThisFrame)
        {
            Vector2 mousePos = Pointer.current.position.ReadValue();
            Ray ray = mainCamera.ScreenPointToRay(mousePos);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                if (hit.collider.gameObject == gameObject || hit.collider.transform.IsChildOf(transform))
                {
                    if (isSelected)
                    {
                        DeselectThisDefender();
                    }
                    else
                    {
                        SelectThisDefender();
                    }
                }
            }
        }
    }

    private void HandleDefenderPlaced(GameObject placedPrefab)
    {
        if (placedPrefab == defenderPrefab)
        {
            StartCooldown();
        }
    }

    private void SelectThisDefender()
    {
        if (isOnCooldown)
        {
            Debug.LogWarning($"[SelectorJar] {defenderPrefab.name} is on cooldown! ({cooldownTimer:F1}s remaining)");
            TriggerWarning($"Cooling down ({cooldownTimer:F1}s)");
            return;
        }

        LevelProgressManager progressManager = Object.FindAnyObjectByType<LevelProgressManager>();
        
        if (progressManager != null && !progressManager.HasEnoughSugar(defenderCost))
        {
            Debug.LogWarning($"[SelectorJar] Not enough sugar to select {defenderPrefab.name}! Cost: {defenderCost}");
            TriggerWarning($"Need {defenderCost} Sugar!");
            return;
        }

        PlacementManager placementManager = Object.FindAnyObjectByType<PlacementManager>();
        if (placementManager != null)
        {
            DefenderSelectorJar[] allJars = Object.FindObjectsByType<DefenderSelectorJar>(FindObjectsInactive.Exclude);
            foreach (DefenderSelectorJar jar in allJars)
            {
                jar.ResetHighlight();
            }

            placementManager.SetSelectedDefender(defenderPrefab, defenderCost);
            isSelected = true;
            HighlightJar();
            Debug.Log($"[SelectorJar] Selected {defenderPrefab.name} (Cost: {defenderCost})!");
        }
    }

    public void DeselectThisDefender()
    {
        PlacementManager placementManager = Object.FindAnyObjectByType<PlacementManager>();
        if (placementManager != null)
        {
            placementManager.SetSelectedDefender(null, 0);
        }

        ResetHighlight();
        Debug.Log($"[SelectorJar] Deselected {defenderPrefab.name}.");
    }

    private void TriggerWarning(string warningMessage)
    {
        if (flashCoroutine != null) StopCoroutine(flashCoroutine);
        flashCoroutine = StartCoroutine(FlashRedRoutine());

        SpawnWarningText(warningMessage);
    }

    private void SpawnWarningText(string message)
    {
        if (floatingTextPrefab == null) return;

        Vector3 spawnPos = transform.position + textOffset;
        GameObject textInstance = Instantiate(floatingTextPrefab, spawnPos, Quaternion.identity);

        TMP_Text tmpText = textInstance.GetComponentInChildren<TMP_Text>();
        if (tmpText != null)
        {
            tmpText.text = message;

            Color targetColor = (errorColor == Color.black || errorColor.a == 0f) ? Color.red : errorColor;
            targetColor.a = 1f; 

            tmpText.enableVertexGradient = false;
            tmpText.color = targetColor;

            Color32 faceColor = tmpText.faceColor;
            faceColor.a = 255;
            tmpText.faceColor = faceColor;
        }
    }

    public void StartCooldown()
    {
        if (flashCoroutine != null) StopCoroutine(flashCoroutine);
        isSelected = false;
        
        isOnCooldown = true;
        cooldownTimer = cooldownDuration;
        
        SetGlassColor(cooldownColor);
        Debug.Log($"[SelectorJar] Cooldown started for {defenderPrefab.name} ({cooldownDuration}s)");
    }

    public bool IsOnCooldown() => isOnCooldown;
    public float GetRemainingCooldown() => Mathf.Max(0f, cooldownTimer);

    private IEnumerator FlashRedRoutine()
    {
        SetGlassColor(errorColor);
        yield return new WaitForSeconds(flashDuration);
        
        if (isOnCooldown)
        {
            float progress = 1f - (cooldownTimer / cooldownDuration);
            SetGlassColor(Color.Lerp(cooldownColor, originalColor, progress));
        }
        else
        {
            SetGlassColor(originalColor);
        }
    }

    public void HighlightJar()
    {
        if (flashCoroutine != null) StopCoroutine(flashCoroutine);
        SetGlassColor(selectedColor);
    }

    public void ResetHighlight()
    {
        if (flashCoroutine != null) StopCoroutine(flashCoroutine);
        isSelected = false;
        
        if (isOnCooldown)
        {
            float progress = 1f - (cooldownTimer / cooldownDuration);
            SetGlassColor(Color.Lerp(cooldownColor, originalColor, progress));
        }
        else
        {
            SetGlassColor(originalColor);
        }
    }

    private void SetGlassColor(Color color)
    {
        if (jarMeshRenderer != null && jarMeshRenderer.materials.Length > glassMaterialIndex)
        {
            Material glassMat = jarMeshRenderer.materials[glassMaterialIndex];
            if (glassMat.HasProperty("_BaseColor"))
            {
                glassMat.SetColor("_BaseColor", color);
            }
            else
            {
                glassMat.color = color;
            }
        }
    }
}