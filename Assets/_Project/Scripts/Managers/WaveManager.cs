
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaveManager : MonoBehaviour
{
    public static WaveManager Instance { get; private set; }

    [System.Serializable]
    public struct EnemySpawnData
    {
        public string enemyName;
        public GameObject prefab;
        [Tooltip("The day this enemy starts appearing in waves (e.g. Day 1, Day 3, Day 5)")]
        public int minDayToSpawn; 
    }

    [Header("Enemy Prefabs")]
    [Tooltip("Standard enemies and the days they unlock")]
    [SerializeField] private List<EnemySpawnData> enemyPrefabs = new List<EnemySpawnData>();

    [Tooltip("Dragon prefab - ONLY spawns on Sunday (Every 7th day)")]
    [SerializeField] private GameObject dragonPrefab;

    [Header("Spawn Position Settings")]
    [SerializeField] private float spawnXCoordinate = 5f;
    [SerializeField] private float spawnYHeight = 0.295f;

    [Header("Lane Setup (Z Coordinates)")]
    [SerializeField] private List<float> laneZCoordinates = new List<float>() 
    { 
        -5.25f, -3.75f, -2.25f, -0.75f, 0.75f, 2.25f, 3.75f, 5.25f 
    };

    [Header("Base Wave Settings")]
    [SerializeField] private float initialWaveDelay = 10f;
    [SerializeField] private float baseSpawnInterval = 5f;
    [SerializeField] private int baseEnemiesPerDay = 10;

    [Header("Difficulty Scaling Per Day")]
    [Tooltip("How much faster enemies spawn per day (in seconds)")]
    [SerializeField] private float intervalDecreasePerDay = 0.4f;
    [Tooltip("Fastest allowed spawn interval")]
    [SerializeField] private float minSpawnInterval = 1f;
    [Tooltip("Additional enemies added to the pool each day")]
    [SerializeField] private int extraEnemiesPerDay = 3;

    [Header("Multi-Spawn / Burst Settings")]
    [Tooltip("Base maximum enemies spawned in a single burst on Day 1")]
    [SerializeField] private int baseMaxBurstCount = 1;

    [Tooltip("How many days it takes to increase the max burst count by +1 (e.g., 2 means +1 every 2 days)")]
    [SerializeField] private int daysPerBurstIncrease = 2;

    [Tooltip("Read-only view in Inspector for today's active max burst cap")]
    [SerializeField] private int currentMaxBurstCount = 1;

    
    [SerializeField] private int currentDay = 1;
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
        if (ProgressionLoopManager.Instance != null)
        {
            currentDay = ProgressionLoopManager.Instance.GetCurrentDay();
        }

        StartNextDay(currentDay);
    }

    public void StartNextDay(int dayNumber)
    {
        currentDay = dayNumber;
        isSpawning = true;

        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdateHUDDayText(currentDay);
        }

        StopAllCoroutines();
        StartCoroutine(SpawnDayRoutine());
    }

    private IEnumerator SpawnDayRoutine()
    {
        yield return new WaitForSeconds(initialWaveDelay);

        float currentInterval = Mathf.Max(minSpawnInterval, baseSpawnInterval - ((currentDay - 1) * intervalDecreasePerDay));
        int totalEnemiesToSpawn = baseEnemiesPerDay + ((currentDay - 1) * extraEnemiesPerDay);

        
        int calculatedMax = baseMaxBurstCount + ((currentDay - 1) / Mathf.Max(1, daysPerBurstIncrease));
        currentMaxBurstCount = Mathf.Clamp(calculatedMax, 1, laneZCoordinates.Count);

        Debug.Log($"[WaveManager] Day {currentDay} Started! Total: {totalEnemiesToSpawn} enemies at {currentInterval:F2}s intervals (Max burst: {currentMaxBurstCount}).");

        int enemiesSpawnedSoFar = 0;

        while (isSpawning && enemiesSpawnedSoFar < totalEnemiesToSpawn)
        {
            int remainingToSpawn = totalEnemiesToSpawn - enemiesSpawnedSoFar;
            int burstCount = Random.Range(1, currentMaxBurstCount + 1);
            burstCount = Mathf.Min(burstCount, remainingToSpawn);

            int actuallySpawned = SpawnEnemyBurst(burstCount);
            enemiesSpawnedSoFar += actuallySpawned;

            if (enemiesSpawnedSoFar >= totalEnemiesToSpawn) break;

            yield return new WaitForSeconds(currentInterval);
        }
    }

    private int SpawnEnemyBurst(int countToSpawn)
    {
        if (!isSpawning) return 0;

        if (laneZCoordinates == null || laneZCoordinates.Count == 0)
        {
            Debug.LogError("[WaveManager] Missing Lane Coordinates!");
            return 0;
        }

        
        List<GameObject> validEnemiesForToday = new List<GameObject>();

        foreach (var enemyData in enemyPrefabs)
        {
            if (enemyData.prefab != null && currentDay >= enemyData.minDayToSpawn)
            {
                validEnemiesForToday.Add(enemyData.prefab);
            }
        }

        bool isSunday = (currentDay % 7 == 0);
        if (isSunday && dragonPrefab != null)
        {
            validEnemiesForToday.Add(dragonPrefab);
        }

        if (validEnemiesForToday.Count == 0)
        {
            Debug.LogError($"[WaveManager] No valid enemies configured for Day {currentDay}! Check Min Day To Spawn values.");
            return 0;
        }

        
        List<float> availableZCoords = new List<float>(laneZCoordinates);
        int spawnedInThisBurst = 0;

        for (int i = 0; i < countToSpawn; i++)
        {
            if (availableZCoords.Count == 0) break;

            int randomIndex = Random.Range(0, availableZCoords.Count);
            float targetZ = availableZCoords[randomIndex];
            availableZCoords.RemoveAt(randomIndex);

            Vector3 spawnPosition = new Vector3(spawnXCoordinate, spawnYHeight, targetZ);

            GameObject randomEnemyPrefab = validEnemiesForToday[Random.Range(0, validEnemiesForToday.Count)];
            if (randomEnemyPrefab != null)
            {
                GameObject spawnedEnemy = Instantiate(randomEnemyPrefab, spawnPosition, Quaternion.identity);
                activeEnemies.Add(spawnedEnemy);
                spawnedInThisBurst++;
            }
        }

        return spawnedInThisBurst;
    }

    public void RegisterEnemyDeath(GameObject enemy)
    {
        if (activeEnemies.Contains(enemy))
        {
            activeEnemies.Remove(enemy);
        }

        activeEnemies.RemoveAll(item => item == null);
    }

    public void StopSpawning()
    {
        isSpawning = false;
        StopAllCoroutines();
        Debug.Log("[WaveManager] Spawning stopped for current day.");
    }
}
