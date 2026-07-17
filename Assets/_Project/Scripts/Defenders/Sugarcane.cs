using UnityEngine;

public class Sugarcane : MonoBehaviour
{
    [Header("Sugar Generation Settings")]
    [Tooltip("Drag your Sugar Cube Prefab here from the Project folder")]
    [SerializeField] private GameObject sugarCubePrefab;

    [Tooltip("How many seconds between each sugar generation")]
    [SerializeField] private float generationInterval = 5f;

    [Tooltip("How high and far the sugar cube gets tossed")]
    [SerializeField] private float tossForceUp = 4f;
    [SerializeField] private float tossForceSide = 2f;

    private float generationTimer;

    private void Start()
    {
        // Initialize the timer
        generationTimer = generationInterval;
    }

    private void Update()
    {
        // Countdown timer
        generationTimer -= Time.deltaTime;

        if (generationTimer <= 0f)
        {
            GenerateSugar();
            generationTimer = generationInterval; // Reset the timer
        }
    }

    public void GenerateSugar()
    {
        if (sugarCubePrefab == null)
        {
            Debug.LogWarning("[Sugarcane] Missing Sugar Cube Prefab reference!");
            return;
        }

        // 1. Spawning the physical cube slightly above the sugarcane's center
        Vector3 spawnOffset = new Vector3(0f, 0.5f, 0f); 
        GameObject spawnedSugar = Instantiate(sugarCubePrefab, transform.position + spawnOffset, Quaternion.identity);

        // 2. Grabbing the Rigidbody to apply the physical toss
        Rigidbody rb = spawnedSugar.GetComponent<Rigidbody>();
        if (rb != null)
        {
            // Generate a random direction so they don't all fly the exact same way
            float randomDirectionX = Random.Range(-1f, 1f);
            float randomDirectionZ = Random.Range(-1f, 1f);
            Vector3 tossDirection = new Vector3(randomDirectionX * tossForceSide, tossForceUp, randomDirectionZ * tossForceSide);

            // Toss the cube!
            rb.AddForce(tossDirection, ForceMode.VelocityChange);
        }

        Debug.Log("[Sugarcane] Successfully generated and tossed a physical sugar cube!");
    }
}