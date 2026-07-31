using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem; 

public class PlacementManager : MonoBehaviour
{
    
    public static event Action<GameObject> OnDefenderPlaced;

    [Header("References")]
    [SerializeField] private GridManager gridManager;

    [Header("Audio Settings")]
    [Tooltip("Sound played when a defender is successfully placed on the grid")]
    [SerializeField] private AudioClip placementSound;
    [Range(0f, 1f)]
    [SerializeField] private float placementVolume = 0.7f;

    [Header("Current Selection")]
    private GameObject activeDefenderPrefab; 
    private int activeDefenderCost = 0;

    [Header("Placement Calibration")]
    [SerializeField] private Vector3 rotationCorrection = new Vector3(-90f, 0f, 0f);

    [Header("Hover Highlight Settings")]
    [Tooltip("Opacity tone for the entire row")]
    [SerializeField] private Color laneHighlightColor = new Color(0f, 0.5f, 1f, 0.2f);
    
    [Tooltip("Higher opacity tone for the specific tile under the cursor")]
    [SerializeField] private Color hoveredTileColor = new Color(0f, 0.5f, 1f, 0.7f);

    [Header("Layer Mask Settings")]
    [Tooltip("Raycast will IGNORE EVERYTHING except this specific tile layer!")]
    [SerializeField] private LayerMask tileLayer;

    public static bool IsPlacementActive = true; 

    
    private List<MeshRenderer> activeHoveredRenderers = new List<MeshRenderer>();
    private int lastHoveredRow = -1;
    private int raycastMask;

    private void Awake()
    {
        
        if (tileLayer.value != 0)
        {
            raycastMask = tileLayer.value;
        }
        else
        {
            Debug.LogWarning("[PlacementManager] 'Tile Layer' is not set in the Inspector! Defaulting to hit all layers.");
            raycastMask = ~0;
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
        DefenderSelectorJar[] allJars = UnityEngine.Object.FindObjectsByType<DefenderSelectorJar>(FindObjectsInactive.Exclude);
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
                Vector3 tileWorldPos = hit.collider.transform.position;
                GridNode hoveredNode = FindClosestNodeToPosition(tileWorldPos);
                MeshRenderer currentTileRenderer = hit.collider.GetComponent<MeshRenderer>();

                if (hoveredNode != null)
                {
                    
                    if (hoveredNode.row != lastHoveredRow)
                    {
                        ResetLastHovered();
                        lastHoveredRow = hoveredNode.row;
                        HighlightRow(hoveredNode.row, currentTileRenderer);
                    }
                    else
                    {
                        
                        UpdateTileOpacities(currentTileRenderer);
                    }
                    return;
                }
            }
        }

        
        ResetLastHovered();
    }

    private void HighlightRow(int targetRow, MeshRenderer activeTileRenderer)
    {
        if (gridManager == null) return;

        
        for (int c = 0; c < 16; c++)
        {
            GridNode node = gridManager.GetNode(targetRow, c);
            if (node != null)
            {
                
                Collider[] hits = Physics.OverlapSphere(node.worldPosition, 0.15f, raycastMask);
                
                foreach (Collider col in hits)
                {
                    if (col.gameObject.name.Contains("GridTileVisual"))
                    {
                        MeshRenderer meshRen = col.GetComponent<MeshRenderer>();
                        if (meshRen != null)
                        {
                            meshRen.enabled = true;
                            activeHoveredRenderers.Add(meshRen);
                        }
                    }
                }
            }
        }

        
        UpdateTileOpacities(activeTileRenderer);
    }

    private void UpdateTileOpacities(MeshRenderer activeTileRenderer)
    {
        foreach (MeshRenderer meshRen in activeHoveredRenderers)
        {
            if (meshRen == null) continue;

            
            if (meshRen == activeTileRenderer)
            {
                meshRen.material.color = hoveredTileColor;
            }
            else
            {
                meshRen.material.color = laneHighlightColor;
            }
        }
    }

    private void ResetLastHovered()
    {
        if (activeHoveredRenderers.Count > 0)
        {
            foreach (MeshRenderer meshRen in activeHoveredRenderers)
            {
                if (meshRen != null)
                {
                    meshRen.enabled = false;
                }
            }
            activeHoveredRenderers.Clear();
        }
        lastHoveredRow = -1;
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

                    LevelProgressManager progressManager = UnityEngine.Object.FindAnyObjectByType<LevelProgressManager>();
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

                    
                    if (SoundFXManager.Instance != null && placementSound != null)
                    {
                        SoundFXManager.Instance.PlaySoundFXClip(placementSound, newDefender.transform, placementVolume);
                    }

                    
                    Defender defenderScript = newDefender.GetComponent<Defender>();
                    if (defenderScript != null)
                    {
                        defenderScript.SetupPlacement(targetNode.row, targetNode.column);
                    }

                    
                    newDefender.SendMessage("OnDefenderPlaced", SendMessageOptions.DontRequireReceiver);

                    targetNode.isOccupied = true;
                    targetNode.occupant = newDefender;

                    if (progressManager != null)
                    {
                        progressManager.AdjustSugarBalance(-activeDefenderCost);
                        Debug.Log($"[PlacementManager] Placed {activeDefenderPrefab.name}! Deducted {activeDefenderCost} sugar.");
                    }

                    
                    GameObject placedPrefab = activeDefenderPrefab;

                    DeselectCurrentDefender();

                    
                    OnDefenderPlaced?.Invoke(placedPrefab);
                }
            }
        }
    }

    private void DeselectCurrentDefender()
    {
        activeDefenderPrefab = null;
        activeDefenderCost = 0;

        DefenderSelectorJar[] allJars = UnityEngine.Object.FindObjectsByType<DefenderSelectorJar>(FindObjectsInactive.Exclude);
        foreach (var jar in allJars)
        {
            jar.ResetHighlight();
        }

        ResetLastHovered();
        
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