using UnityEngine;
using UnityEngine.InputSystem; 
using TMPro; 

public class SugarCubeCollector : MonoBehaviour
{
    [Header("Sugar Settings")]
    [SerializeField] private int sugarValue = 25;
    
    [Header("Layer Filtering")]
    [Tooltip("Set this ONLY to the layer your Sugar Cube is assigned to (e.g., 'Pickup' or 'Sugar') so it ignores Defenders.")]
    [SerializeField] private LayerMask pickupLayer;

    [Header("Auto-Collect Settings")]
    [Tooltip("Chance (0 to 1) for the sugar to auto-collect immediately upon spawning.")]
    [Range(0f, 1f)]
    [SerializeField] private float instantCollectChance = 0.2f;

    [Tooltip("How many seconds the sugar stays on the board before auto-collecting if not picked up instantly or clicked")]
    [SerializeField] private float lifeSpan = 30f;

    [Header("Floating Text Settings")]
    [Tooltip("Drag your enemy floating text popup prefab here")]
    [SerializeField] private GameObject floatingTextPrefab;
    [Tooltip("Vertical offset above the cube where the text should appear")]
    [SerializeField] private Vector3 textOffset = new Vector3(0f, 0.5f, 0f);

    private Camera mainCamera;
    private float age = 0f;
    private bool isCollected = false;

    private void Start()
    {
        mainCamera = Camera.main;

        
        if (Random.value <= instantCollectChance)
        {
            Debug.Log("[SugarCube] Lucky spawn! Instantly auto-collecting sugar cube.");
            Collect();
        }
    }

    private void Update()
    {
        if (isCollected) return;

        
        age += Time.deltaTime;
        if (age >= lifeSpan)
        {
            Debug.Log($"[SugarCube] Auto-collecting sugar cube after {lifeSpan} seconds of sitting on the board!");
            Collect();
            return;
        }

        
        if (Pointer.current != null && Pointer.current.press.wasPressedThisFrame)
        {
            Vector2 pointerPosition = Pointer.current.position.ReadValue();
            Ray ray = mainCamera.ScreenPointToRay(pointerPosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, Mathf.Infinity, pickupLayer))
            {
                if (hit.collider.gameObject == gameObject)
                {
                    Collect();
                }
            }
        }
    }

    private void Collect()
    {
        if (isCollected) return; 
        isCollected = true; 

        LevelProgressManager progressManager = Object.FindAnyObjectByType<LevelProgressManager>();
        if (progressManager != null)
        {
            progressManager.CollectPhysicalSugar(sugarValue);
        }

        SpawnFloatingText();

        Destroy(gameObject); 
    }

    private void SpawnFloatingText()
    {
        if (floatingTextPrefab == null) return;

        Vector3 spawnPosition = transform.position + textOffset;
        GameObject textInstance = Instantiate(floatingTextPrefab, spawnPosition, Quaternion.identity);

        TMP_Text tmpText = textInstance.GetComponentInChildren<TMP_Text>();
        if (tmpText != null)
        {
            tmpText.text = $"+{sugarValue}";
        }
    }
}