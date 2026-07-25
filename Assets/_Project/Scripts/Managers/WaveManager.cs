using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaveManager : MonoBehaviour
{
    public static WaveManager Instance { get; private set; }

    [Header("Enemy Prefabs")]
    [Tooltip("Add all enemy prefabs that can spawn during waves (e.g., GummyBat, SmoresIsopod)")]
    [SerializeField] private List<GameObject> enemyPrefabs = new List<GameObject>();

    [Header("Spawn Position Settings")]
    [SerializeField] private float spawnXCoordinate = 5f;
    [SerializeField] private float spawnYHeight = 0.295f;

    [Header("Lane Setup (Z Coordinates)")]
    [SerializeField] private List<float> laneZCoordinates = new List<float>() { -1.5f, 0f, 1.5f };

    [Header("Wave Timing Settings")]
    [SerializeField] private float initialWaveDelay = 10f;
    [SerializeField] private float baseSpawnInterval = 5f;

    private bool isSpawning = true;
    private List<GameObject> activeEnemies = new List<GameObject>();

    private void Awake()
    {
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
        yield return new WaitForSeconds(initialWaveDelay);

        while (isSpawning)
        {
            SpawnEnemyInRandomLane();
            yield return new WaitForSeconds(baseSpawnInterval);
        }
    }

    private void SpawnEnemyInRandomLane()
    {
        if (enemyPrefabs == null || enemyPrefabs.Count == 0)
        {
            Debug.LogError("[WaveManager] No enemy prefabs assigned in the Inspector!");
            return;
        }

        if (laneZCoordinates == null || laneZCoordinates.Count == 0)
        {
            Debug.LogError("[WaveManager] No lane Z coordinates set up in the Inspector!");
            return;
        }

        // 1. Pick a random lane Z position
        float targetZ = laneZCoordinates[Random.Range(0, laneZCoordinates.Count)];
        Vector3 spawnPosition = new Vector3(spawnXCoordinate, spawnYHeight, targetZ);

        // 2. Pick a random enemy prefab from the list
        GameObject randomEnemyPrefab = enemyPrefabs[Random.Range(0, enemyPrefabs.Count)];

        if (randomEnemyPrefab == null)
        {
            Debug.LogError("[WaveManager] Selected an empty/null enemy slot in enemyPrefabs list!");
            return;
        }

        // 3. Instantiate the selected enemy
        GameObject spawnedEnemy = Instantiate(randomEnemyPrefab, spawnPosition, Quaternion.identity);
        activeEnemies.Add(spawnedEnemy);
        
        Debug.Log($"[WaveManager] Spawned {spawnedEnemy.name} at {spawnPosition}");
    }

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