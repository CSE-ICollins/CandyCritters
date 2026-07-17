using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaveManager : MonoBehaviour
{
    // Singleton Instance so GummyBatAI can talk to it
    public static WaveManager Instance { get; private set; }

    [Header("Enemy Prefabs")]
    [Tooltip("The Gummy Bat placeholder cube prefab.")]
    [SerializeField] private GameObject gummyBatPrefab;

    [Header("Spawn Position Settings")]
    [Tooltip("Where along the X-axis the enemies spawn.")]
    [SerializeField] private float spawnXCoordinate = 5f;
    
    [Tooltip("The exact Y height of your cutting board surface (0.295f).")]
    [SerializeField] private float spawnYHeight = 0.295f;

    [Header("Lane Setup (Z Coordinates)")]
    [Tooltip("Add the exact Z-positions of each lane here (e.g. -1.5, 0, 1.5). The wave spawner will choose randomly from this list.")]
    [SerializeField] private List<float> laneZCoordinates = new List<float>() { -1.5f, 0f, 1.5f };

    [Header("Wave Timing Settings")]
    [Tooltip("How many seconds between enemy spawns.")]
    [SerializeField] private float baseSpawnInterval = 5f;

    private bool isSpawning = true;
    private List<GameObject> activeEnemies = new List<GameObject>();

    private void Awake()
    {
        // Setup Singleton
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        StartCoroutine(SpawnWaveRoutine());
    }

    private IEnumerator SpawnWaveRoutine()
    {
        yield return new WaitForSeconds(3f);

        while (isSpawning)
        {
            SpawnEnemyInRandomLane();
            yield return new WaitForSeconds(baseSpawnInterval);
        }
    }

    private void SpawnEnemyInRandomLane()
    {
        if (gummyBatPrefab == null)
        {
            Debug.LogError("[WaveManager] Gummy Bat Prefab is missing!");
            return;
        }

        if (laneZCoordinates == null || laneZCoordinates.Count == 0)
        {
            Debug.LogError("[WaveManager] No lane Z coordinates set up in the Inspector!");
            return;
        }

        // Pick a random Z coordinate from our Inspector list
        float targetZ = laneZCoordinates[Random.Range(0, laneZCoordinates.Count)];

        // Calculate spawn position using the perfect board height
        Vector3 spawnPosition = new Vector3(spawnXCoordinate, spawnYHeight, targetZ);

        // Spawn!
        GameObject spawnedEnemy = Instantiate(gummyBatPrefab, spawnPosition, Quaternion.identity);
        activeEnemies.Add(spawnedEnemy);
        
        Debug.Log($"[WaveManager] Spawned enemy at {spawnPosition}");
    }

    // This is the function GummyBatAI was trying to find!
    public void RegisterEnemyDeath(GameObject enemy)
    {
        if (activeEnemies.Contains(enemy))
        {
            activeEnemies.Remove(enemy);
        }
        Debug.Log($"[WaveManager] Registered death of: {enemy.name}");
    }

    public void StopSpawning()
    {
        isSpawning = false;
    }
}