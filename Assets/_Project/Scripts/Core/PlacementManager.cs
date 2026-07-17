using UnityEngine;
using UnityEngine.InputSystem; 

public class PlacementManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GridManager gridManager;

    [Header("Current Selection")]
    [Tooltip("The active defender prefab to place (set dynamically by selecting jars!)")]
    private GameObject activeDefenderPrefab; 
    
    [Tooltip("The cost of the currently selected defender")]
    private int activeDefenderCost = 0;

    [Header("Rotation Calibration")]
    [Tooltip("Adjust these values to counteract Blender's default import rotation")]
    [SerializeField] private Vector3 rotationCorrection = new Vector3(-90f, 0f, 0f);

    [Header("Hover Highlight Settings")]
    [SerializeField] private Color highlightColor = new Color(0f, 0.5f, 1f, 0.4f); // Semi-transparent blue

    // Static safety toggle to freeze mouse interaction when menus pop up
    public static bool IsPlacementActive = true; 

    private MeshRenderer lastHoveredRenderer;

    private void Update()
    {
        // Safety lock: Stop highlighting or placement checking if the Victory screen is up
        if (!IsPlacementActive)
        {
            ResetLastHovered();
            return;
        }

        // Only show hover highlights if the player has actually selected a defender from a jar!
        if (activeDefenderPrefab != null)
        {
            HandleHoverHighlight();

            if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            {
                TryPlaceDefender();
            }
        }
        else
        {
            // If nothing is selected, make sure we aren't highlighting tiles
            ResetLastHovered();
        }
    }

    // --- Called by your DefenderSelectorJar script when clicked ---
    public void SetSelectedDefender(GameObject defenderPrefab, int cost)
    {
        // Deselect previous jar highlights in the scene first (Unity 6 optimized)
        DefenderSelectorJar[] allJars = Object.FindObjectsByType<DefenderSelectorJar>(FindObjectsInactive.Exclude);
        foreach (var jar in allJars)
        {
            jar.ResetHighlight();
        }

        // Assign our new selection
        activeDefenderPrefab = defenderPrefab;
        activeDefenderCost = cost;

        Debug.Log($"[PlacementManager] Active selection updated to: {defenderPrefab.name} (Cost: {cost})");
    }

    private void HandleHoverHighlight()
    {
        Vector2 mousePosition = Mouse.current.position.ReadValue();
        Ray ray = Camera.main.ScreenPointToRay(mousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit))
        {
            if (hit.collider.gameObject.name.Contains("GridTileVisual"))
            {
                MeshRenderer meshRen = hit.collider.GetComponent<MeshRenderer>();
                if (meshRen != null)
                {
                    if (lastHoveredRenderer != meshRen)
                    {
                        ResetLastHovered();
                        
                        lastHoveredRenderer = meshRen;
                        
                        meshRen.enabled = true; 
                        meshRen.material.color = highlightColor;
                    }
                    return;
                }
            }
        }

        ResetLastHovered();
    }

    private void ResetLastHovered()
    {
        if (lastHoveredRenderer != null)
        {
            lastHoveredRenderer.enabled = false; 
            lastHoveredRenderer = null;
        }
    }

    private void TryPlaceDefender()
    {
        // Absolute safety check: Do nothing if no plant is selected
        if (activeDefenderPrefab == null) return;

        Vector2 mousePosition = Mouse.current.position.ReadValue();
        Ray ray = Camera.main.ScreenPointToRay(mousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit))
        {
            if (hit.collider.gameObject.name.Contains("GridTileVisual"))
            {
                Vector3 tileWorldPos = hit.collider.transform.position;
                GridNode targetNode = FindClosestNodeToPosition(tileWorldPos);

                if (targetNode != null)
                {
                    if (targetNode.isOccupied)
                    {
                        Debug.LogWarning("This tile is already occupied!");
                        return;
                    }

                    // --- ECONOMY CHECK ---
                    LevelProgressManager progressManager = Object.FindAnyObjectByType<LevelProgressManager>();
                    if (progressManager != null)
                    {
                        int currentSugar = PlayerPrefs.GetInt("SavedSugarBalance", 500);

                        if (currentSugar < activeDefenderCost)
                        {
                            Debug.LogWarning($"[PlacementManager] Cannot place! You need {activeDefenderCost} sugar, but only have {currentSugar}.");
                            return; 
                        }
                    }

                    Quaternion finalRotation = Quaternion.Euler(rotationCorrection);
                    Vector3 spawnPos = new Vector3(tileWorldPos.x, tileWorldPos.y + 0.5f, tileWorldPos.z);

                    // Spawn our dynamically selected defender prefab!
                    GameObject newDefender = Instantiate(activeDefenderPrefab, spawnPos, finalRotation);
                    newDefender.transform.SetParent(this.transform);

                    Defender defenderScript = newDefender.GetComponent<Defender>();
                    if (defenderScript != null)
                    {
                        defenderScript.SetupPlacement(targetNode.row, targetNode.column);
                    }

                    targetNode.isOccupied = true;
                    targetNode.occupant = newDefender;

                    // --- ECONOMY DEDUCTION ---
                    if (progressManager != null)
                    {
                        progressManager.AdjustSugarBalance(-activeDefenderCost);
                        Debug.Log($"[PlacementManager] Placed {activeDefenderPrefab.name}! Deducted {activeDefenderCost} sugar.");
                    }

                    // Cleanly deselect and turn off jar highlight glow
                    DeselectCurrentDefender();
                }
            }
        }
    }

    private void DeselectCurrentDefender()
    {
        activeDefenderPrefab = null;
        activeDefenderCost = 0;

        // Reset all selection jars in the scene back to normal
        DefenderSelectorJar[] allJars = Object.FindObjectsByType<DefenderSelectorJar>(FindObjectsInactive.Exclude);
        foreach (var jar in allJars)
        {
            jar.ResetHighlight();
        }
        
        Debug.Log("[PlacementManager] Defender placed. Selection cleared.");
    }

    private GridNode FindClosestNodeToPosition(Vector3 tilePosition)
    {
        GridNode closestNode = null;
        float closestDistance = Mathf.Infinity;

        for (int r = 0; r < 8; r++)
        {
            for (int c = 0; c < 16; c++)
            {
                GridNode node = gridManager.GetNode(r, c);
                if (node != null)
                {
                    float distance = Vector3.Distance(tilePosition, node.worldPosition);
                    if (distance < closestDistance)
                    {
                        closestDistance = distance;
                        closestNode = node;
                    }
                }
            }
        }
        return closestNode;
    }
}