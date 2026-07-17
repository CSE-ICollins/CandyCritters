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
    [Tooltip("Drag the MeshRenderer of the jar here to let it glow when selected")]
    [SerializeField] private MeshRenderer jarMeshRenderer;
    [SerializeField] private Color selectedColor = Color.yellow;
    
    private Color originalColor;
    private Camera mainCamera;

    private void Start()
    {
        mainCamera = Camera.main;
        if (jarMeshRenderer != null)
        {
            originalColor = jarMeshRenderer.material.color;
        }
    }

    private void Update()
    {
        // Raycast click-detection specifically looking for this jar
        if (Pointer.current != null && Pointer.current.press.wasPressedThisFrame)
        {
            Vector2 mousePos = Pointer.current.position.ReadValue();
            Ray ray = mainCamera.ScreenPointToRay(mousePos);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                if (hit.collider.gameObject == gameObject || hit.collider.transform.IsChildOf(transform))
                {
                    SelectThisDefender();
                }
            }
        }
    }

    private void SelectThisDefender()
    {
        PlacementManager placementManager = Object.FindAnyObjectByType<PlacementManager>();
        if (placementManager != null)
        {
            // Pass the prefab and cost over to the PlacementManager!
            placementManager.SetSelectedDefender(defenderPrefab, defenderCost);
            
            // Visual feedback: Light up this jar (and we'll reset other jars later)
            HighlightJar();
            Debug.Log($"[SelectorJar] Selected {defenderPrefab.name} (Cost: {defenderCost})!");
        }
    }

    public void HighlightJar()
    {
        if (jarMeshRenderer != null)
        {
            jarMeshRenderer.material.color = selectedColor;
        }
    }

    public void ResetHighlight()
    {
        if (jarMeshRenderer != null)
        {
            jarMeshRenderer.material.color = originalColor;
        }
    }
}