using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class EnemySpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject[] enemyPrefabs;
    [SerializeField] private GameObject spawner;

    [Header("Attributes")]
    [SerializeField] private int baseEnemies = 8;
    [SerializeField] private float enemiesPerSecond = 0.5f;
    [SerializeField] private float difficultScalingFactor = 0.75f;
    [SerializeField] private float enemiesPerSecondCap = 15f;

    [Header("Events")]
    public static UnityEvent onEnemyDestroy = new();

    [HideInInspector] public static EnemySpawner instance;
    [HideInInspector] public UnityEvent startWave = new();

    private int currentWave = 1;
    private int currentWaveIndex = 0;
    private float timeSinceLastSpawn;
    private int enemiesAlive = 0;
    private float eps; //enemies per second
    private int enemiesLeftToSPawn = 0;
    private bool isSpawning = false;

    private void Awake()
    {
        instance = this;
        onEnemyDestroy.AddListener(EnemyDestroyed);
        startWave.AddListener(StartWave);
    }
    private void Update()
    {
        if (!isSpawning) return;
        timeSinceLastSpawn += Time.deltaTime;

        if (timeSinceLastSpawn >= (1f / eps) && enemiesLeftToSPawn > 0)
        {
            SpawnEnemie();
            enemiesLeftToSPawn--;
            enemiesAlive++;
            timeSinceLastSpawn = 0f;
        }

        if (enemiesAlive == 0 && enemiesLeftToSPawn == 0)
            EndWave();
    }
    private void EnemyDestroyed()
    {
        enemiesAlive--;
    }
    private void StartWave()
    {
        isSpawning = true;
        enemiesLeftToSPawn = EnemiesPerWave();
        eps = EnemiesPerSecond();
    }
    private void EndWave()
    {
        DayNight.startNightEvent?.Invoke();
        isSpawning = false;
        timeSinceLastSpawn = 0f;
        currentWave++;
        if (currentWave == 3) currentWaveIndex = 5;
        if (currentWave == 5) currentWaveIndex = 7;
    }
    private void SpawnEnemie()
    {
        int index = Random.Range(0, currentWaveIndex);
        GameObject prefabToSpawn = enemyPrefabs[0]; // enemyPrefabs[index]
        Instantiate(prefabToSpawn, spawner.transform.position, Quaternion.identity);
    }
    private int EnemiesPerWave()
    {
        return Mathf.RoundToInt(baseEnemies * Mathf.Pow(currentWave, difficultScalingFactor));
    }
    private float EnemiesPerSecond()
    {
        return Mathf.Clamp(enemiesPerSecond * Mathf.Pow(currentWave, difficultScalingFactor), 0f, enemiesPerSecondCap);
    }
}
