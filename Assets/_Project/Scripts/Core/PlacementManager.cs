using UnityEngine;
using UnityEngine.InputSystem; 

public class PlacementManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GridManager gridManager;

    [Header("Current Selection")]
    private GameObject activeDefenderPrefab; 
    private int activeDefenderCost = 0;

    [Header("Placement Calibration")]
    [SerializeField] private Vector3 rotationCorrection = new Vector3(-90f, 0f, 0f);

    [Header("Hover Highlight Settings")]
    [SerializeField] private Color highlightColor = new Color(0f, 0.5f, 1f, 0.4f);

    [Header("Layer Mask Settings")]
    [SerializeField] private LayerMask ignoreLayers;

    public static bool IsPlacementActive = true; 

    private MeshRenderer lastHoveredRenderer;
    private int raycastMask;

    private void Awake()
    {
        // Ignore the "onBoard" layer automatically
        int onBoardLayer = LayerMask.NameToLayer("onBoard");
        if (onBoardLayer != -1)
        {
            raycastMask = ~(1 << onBoardLayer);
        }
        else
        {
            raycastMask = ~0; // Default to all layers if "onBoard" doesn't exist
        }
    }

    private void Update()
    {
        if (!IsPlacementActive)
        {
            ResetLastHovered();
            return;
        }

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
            ResetLastHovered();
        }
    }

    public void SetSelectedDefender(GameObject defenderPrefab, int cost)
    {
        DefenderSelectorJar[] allJars = Object.FindObjectsByType<DefenderSelectorJar>(FindObjectsInactive.Exclude);
        foreach (var jar in allJars)
        {
            jar.ResetHighlight();
        }

        activeDefenderPrefab = defenderPrefab;
        activeDefenderCost = cost;

        Debug.Log($"[PlacementManager] Active selection updated to: {defenderPrefab.name} (Cost: {cost})");
    }

    private void HandleHoverHighlight()
    {
        Vector2 mousePosition = Mouse.current.position.ReadValue();
        Ray ray = Camera.main.ScreenPointToRay(mousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 100f, raycastMask))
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
        if (activeDefenderPrefab == null) return;

        Vector2 mousePosition = Mouse.current.position.ReadValue();
        Ray ray = Camera.main.ScreenPointToRay(mousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 100f, raycastMask))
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

                    LevelProgressManager progressManager = Object.FindAnyObjectByType<LevelProgressManager>();
                    if (progressManager != null)
                    {
                        int currentSugar = PlayerPrefs.GetInt("SavedSugarBalance", 200);

                        if (currentSugar < activeDefenderCost)
                        {
                            Debug.LogWarning($"[PlacementManager] Cannot place! You need {activeDefenderCost} sugar, but only have {currentSugar}.");
                            return; 
                        }
                    }

                    Quaternion finalRotation = Quaternion.Euler(rotationCorrection);
                    Vector3 spawnPos = new Vector3(tileWorldPos.x, tileWorldPos.y + 0.5f, tileWorldPos.z);

                    GameObject newDefender = Instantiate(activeDefenderPrefab, spawnPos, finalRotation);
                    newDefender.transform.SetParent(this.transform, true);

                    // Notify base Defender script
                    Defender defenderScript = newDefender.GetComponent<Defender>();
                    if (defenderScript != null)
                    {
                        defenderScript.SetupPlacement(targetNode.row, targetNode.column);
                    }

                    // Notify ANY attached script (e.g. Sugarcane/SugarProducer) that placement is complete
                    newDefender.SendMessage("OnDefenderPlaced", SendMessageOptions.DontRequireReceiver);

                    targetNode.isOccupied = true;
                    targetNode.occupant = newDefender;

                    if (progressManager != null)
                    {
                        progressManager.AdjustSugarBalance(-activeDefenderCost);
                        Debug.Log($"[PlacementManager] Placed {activeDefenderPrefab.name}! Deducted {activeDefenderCost} sugar.");
                    }

                    DeselectCurrentDefender();
                }
            }
        }
    }

    private void DeselectCurrentDefender()
    {
        activeDefenderPrefab = null;
        activeDefenderCost = 0;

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