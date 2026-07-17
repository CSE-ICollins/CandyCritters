using UnityEngine;
using UnityEngine.InputSystem; 

public class SugarCubeCollector : MonoBehaviour
{
    [Header("Sugar Settings")]
    [SerializeField] private int sugarValue = 25;
    
    [Header("Auto-Collect Settings")]
    [Tooltip("How many seconds the sugar stays on the board before auto-collecting")]
    [SerializeField] private float lifeSpan = 10f;

    private Camera mainCamera;
    private float age = 0f;
    private bool isCollected = false;

    private void Start()
    {
        mainCamera = Camera.main;
    }

    private void Update()
    {
        if (isCollected) return;

        // 1. Tick the lifetime clock forward
        age += Time.deltaTime;
        if (age >= lifeSpan)
        {
            Debug.Log($"[SugarCube] Auto-collecting sugar cube after {lifeSpan} seconds of sitting on the board!");
            Collect();
            return;
        }

        // 2. Handle standard clicking via Pointer
        if (Pointer.current != null && Pointer.current.press.wasPressedThisFrame)
        {
            Vector2 pointerPosition = Pointer.current.position.ReadValue();
            Ray ray = mainCamera.ScreenPointToRay(pointerPosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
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
        // Guard flag to prevent double-collection bugs
        isCollected = true; 

        LevelProgressManager progressManager = Object.FindAnyObjectByType<LevelProgressManager>();
        if (progressManager != null)
        {
            // Give the player their sugar!
            progressManager.CollectPhysicalSugar(sugarValue);
        }

        // Clean up the physical object
        Destroy(gameObject); 
    }
}