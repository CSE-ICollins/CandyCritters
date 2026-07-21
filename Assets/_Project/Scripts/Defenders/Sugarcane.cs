using UnityEngine;

public class Sugarcane : MonoBehaviour
{
    [Header("Sugar Generation Settings")]
    [Tooltip("Drag your Sugar Cube Prefab here from the Project folder")]
    [SerializeField] private GameObject sugarCubePrefab;

    [Tooltip("How many seconds between each sugar generation")]
    [SerializeField] private float generationInterval = 5f;

    [Tooltip("How high and far the sugar cube gets tossed")]
    [SerializeField] private float tossForceUp = 3f;
    [SerializeField] private float tossForceSide = 1.5f;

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

        // Always spawn elevated strictly in WORLD UP (Vector3.up) so it never clips under tiles
        Vector3 spawnPoint = transform.position + (Vector3.up * 1.2f); 
        
        GameObject spawnedSugar = Instantiate(sugarCubePrefab, spawnPoint, Quaternion.identity);

        Rigidbody rb = spawnedSugar.GetComponent<Rigidbody>();
        if (rb != null)
        {
            float randomX = Random.Range(-1f, 1f) * tossForceSide;
            float randomZ = Random.Range(-1f, 1f) * tossForceSide;

            // Force pure World Up for the arc jump so rotationCorrection doesn't throw it into the floor
            Vector3 tossVector = new Vector3(randomX, tossForceUp, randomZ);

            rb.isKinematic = false; // Ensure physics is active
            rb.AddForce(tossVector, ForceMode.Impulse);
        }
        else
        {
            Debug.LogWarning("[Sugarcane] Spawned sugar cube, but it is missing a Rigidbody component!");
        }

        Debug.Log("[Sugarcane] Successfully generated a sugar cube at position: " + spawnPoint);
    }
}