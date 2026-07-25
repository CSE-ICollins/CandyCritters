using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class DefenderSelectorJar : MonoBehaviour
{
    [Header("Defender Configuration")]
    [Tooltip("The actual sugarcane prefab asset we want this jar to select")]
    [SerializeField] private GameObject defenderPrefab;
    
    [Tooltip("The cost of this defender (e.g., 150)")]
    [SerializeField] private int defenderCost = 150;

    [Header("Visual Highlight")]
    [Tooltip("Drag the MeshRenderer of the jar here")]
    [SerializeField] private MeshRenderer jarMeshRenderer;
    
    [Tooltip("The index of the Glass material in your MeshRenderer's Materials array (0, 1, 2, etc.)")]
    [SerializeField] private int glassMaterialIndex = 1; 
    
    [SerializeField] private Color selectedColor = Color.yellow;
    [SerializeField] private Color errorColor = Color.red;
    [SerializeField] private float flashDuration = 0.25f;
    
    private Color originalColor;
    private Camera mainCamera;
    private Coroutine flashCoroutine;
    private bool isSelected = false;

    private void Start()
    {
        mainCamera = Camera.main;

        // Fetch original color specifically from the glass material slot
        if (jarMeshRenderer != null && jarMeshRenderer.materials.Length > glassMaterialIndex)
        {
            Material glassMat = jarMeshRenderer.materials[glassMaterialIndex];
            originalColor = glassMat.HasProperty("_BaseColor") ? glassMat.GetColor("_BaseColor") : glassMat.color;
        }
    }

    private void Update()
    {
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

    private void SelectThisDefender()
    {
        LevelProgressManager progressManager = Object.FindAnyObjectByType<LevelProgressManager>();
        
        if (progressManager != null && !progressManager.HasEnoughSugar(defenderCost))
        {
            Debug.LogWarning($"[SelectorJar] Not enough sugar to select {defenderPrefab.name}! Cost: {defenderCost}");
            
            if (flashCoroutine != null) StopCoroutine(flashCoroutine);
            flashCoroutine = StartCoroutine(FlashRedRoutine());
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

    private IEnumerator FlashRedRoutine()
    {
        SetGlassColor(errorColor);
        yield return new WaitForSeconds(flashDuration);
        SetGlassColor(originalColor);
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
        SetGlassColor(originalColor);
    }

    // Helper method to update only the glass material safely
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