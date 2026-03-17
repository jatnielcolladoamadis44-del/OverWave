using System.Collections;
using UnityEngine;

public class WaveManager : MonoBehaviour
{
    public static WaveManager Instance { get; private set; }

    [Header("Wave Settings")]
    public int currentWave = 0;
    public int enemiesPerWave = 5;
    public int enemiesIncreasePerWave = 3;
    public float timeBetweenSpawns = 1.5f;
    public float timeBetweenWaves = 5f;

    [Header("Spawning")]
    public GameObject[] enemyPrefabs;
    public Transform[] spawnPoints;

    [Header("Chest")]
    public GameObject chestPrefab;
    public Transform chestSpawnPoint;

    [Header("State")]
    public int enemiesAlive = 0;
    public bool waveInProgress = false;
    public bool betweenWaves = false;

    private int _totalEnemiesThisWave = 0;
    private int _enemiesSpawned = 0;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    private void Start()
    {
        StartCoroutine(StartNextWave());
    }

    IEnumerator StartNextWave()
    {
        currentWave++;
        _totalEnemiesThisWave = enemiesPerWave + (currentWave - 1) * enemiesIncreasePerWave;
        _enemiesSpawned = 0;
        enemiesAlive = 0;
        waveInProgress = true;
        betweenWaves = false;

        UIManager.Instance?.UpdateWaveText(currentWave);
        UIManager.Instance?.ShowWaveBanner($"OLEADA {currentWave}");

        yield return new WaitForSeconds(2f);

        while (_enemiesSpawned < _totalEnemiesThisWave)
        {
            SpawnEnemy();
            _enemiesSpawned++;
            yield return new WaitForSeconds(timeBetweenSpawns);
        }
    }

    void SpawnEnemy()
    {
        if (spawnPoints.Length == 0) return;
        Transform spawnPt = spawnPoints[Random.Range(0, spawnPoints.Length)];
        GameObject prefab = enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];
        if (currentWave >= 3 && enemyPrefabs.Length > 1)
            prefab = enemyPrefabs[Random.Range(1, enemyPrefabs.Length)];
        Instantiate(prefab, spawnPt.position, Quaternion.identity);
        enemiesAlive++;
    }

    public void OnEnemyDied()
    {
        enemiesAlive--;
        if (enemiesAlive <= 0 && _enemiesSpawned >= _totalEnemiesThisWave)
            StartCoroutine(WaveCompleted());
    }

    IEnumerator WaveCompleted()
    {
        waveInProgress = false;
        betweenWaves = true;
        UIManager.Instance?.ShowWaveBanner($"¡OLEADA {currentWave} COMPLETADA!");
        yield return new WaitForSeconds(2f);
        if (chestPrefab != null && chestSpawnPoint != null)
        {
            Instantiate(chestPrefab, chestSpawnPoint.position, Quaternion.identity);
            UIManager.Instance?.ShowMessage("¡Un cofre apareció! Pulsa E para abrirlo.");
        }
        yield return new WaitForSeconds(timeBetweenWaves);
        StartCoroutine(StartNextWave());
    }
}