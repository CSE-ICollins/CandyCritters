using System.Collections;
using UnityEngine;

public class Sugarcane : MonoBehaviour
{
    [Header("Sugar Generation Settings")]
    [Tooltip("Drag your Sugar Cube Prefab here from the Project folder")]
    [SerializeField] private GameObject sugarCubePrefab;

    [Tooltip("How many seconds between each sugar generation")]
    [SerializeField] private float generationInterval = 5f;

    [Header("Physics Toss Settings")]
    [Tooltip("How high the sugar cube gets tossed upward")]
    [SerializeField] private float tossForceUp = 3f;

    [Tooltip("How far sideways the sugar cube can drift")]
    [SerializeField] private float tossForceSide = 1.5f;

    [Header("Ground Constraints")]
    [Tooltip("The exact Y world position of your floor/lawn surface")]
    [SerializeField] private float floorY = 0f;

    private float generationTimer;

    private void Start()
    {
        // Reset timer on spawn
        generationTimer = generationInterval;
    }

    private void Update()
    {
        generationTimer -= Time.deltaTime;

        if (generationTimer <= 0f)
        {
            GenerateSugar();
            generationTimer = generationInterval;
        }
    }

    // Called automatically by PlacementManager.cs SendMessage
    public void OnDefenderPlaced()
    {
        generationTimer = generationInterval;
        Debug.Log("[Sugarcane] Activated timer upon grid placement!");
    }

    public void GenerateSugar()
    {
        if (sugarCubePrefab == null)
        {
            Debug.LogError("[Sugarcane] Cannot spawn! 'Sugar Cube Prefab' is NULL in the Inspector on " + gameObject.name);
            return;
        }

        // Spawn elevated in World Up so it never clips under tiles
        Vector3 spawnPoint = transform.position + (Vector3.up * 1.2f); 
        
        GameObject spawnedSugar = Instantiate(sugarCubePrefab, spawnPoint, Quaternion.identity);

        Rigidbody rb = spawnedSugar.GetComponent<Rigidbody>();
        if (rb != null)
        {
            // Lock rotation so the sugar cube doesn't tumble or roll away
            rb.constraints = RigidbodyConstraints.FreezeRotation;

            float randomX = Random.Range(-1f, 1f) * tossForceSide;
            float randomZ = Random.Range(-1f, 1f) * tossForceSide;

            Vector3 tossVector = new Vector3(randomX, tossForceUp, randomZ);

            rb.isKinematic = false; // Activate physics for the launch
            rb.AddForce(tossVector, ForceMode.Impulse);

            // Launch routine on the spawned cube to monitor its flight & enforce landing
            StartCoroutine(MonitorSugarLanding(spawnedSugar, rb));
        }
        else
        {
            Debug.LogWarning("[Sugarcane] Spawned sugar cube, but it is missing a Rigidbody component!");
        }

        Debug.Log("[Sugarcane] Successfully generated a sugar cube at position: " + spawnPoint);
    }

    private IEnumerator MonitorSugarLanding(GameObject sugarCube, Rigidbody rb)
    {
        bool hasLanded = false;

        while (!hasLanded)
        {
            // If player collected the cube mid-air, exit gracefully
            if (sugarCube == null) yield break;

            // Catch condition 1: Cube hits or falls below floor level
            if (sugarCube.transform.position.y <= floorY)
            {
                hasLanded = true;
            }

            yield return null;
        }

        // Final landing cleanup
        if (sugarCube != null)
        {
            // Snap Y flush to the lawn level
            Vector3 safePosition = sugarCube.transform.position;
            safePosition.y = floorY;
            sugarCube.transform.position = safePosition;

            // Freeze physics so it remains stationary on the floor
            if (rb != null)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
                rb.isKinematic = true;
            }
        }
    }
}