using System.Collections;
using UnityEngine;

public class WaveSpawner : MonoBehaviour
{
    [Header("References")]
    public GameObject enemyPrefab;
    public Transform spawnPoint;

    [Header("Timing Settings")]
    public float timeBetweenWaves = 5f;
    public float timeBetweenEnemies = 1f;

    [Header("Status (Read Only)")]
    public int currentWaveCount = 0;

    private void Start()
    {
        // Start the controlled wave spawning sequence
        StartCoroutine(SpawnSequence());
    }

    private IEnumerator SpawnSequence()
    {
        // Wave 1: Exactly 3 enemies
        yield return StartCoroutine(SpawnWave(1, 3));
        yield return new WaitForSeconds(timeBetweenWaves);

        // Wave 2: Exactly 7 enemies
        yield return StartCoroutine(SpawnWave(2, 6));
        yield return new WaitForSeconds(timeBetweenWaves);

        // Wave 3: Exactly 10 enemies
        yield return StartCoroutine(SpawnWave(3, 7));

        // After all waves are spawned, wait until no enemies are left on screen
        while (GameObject.FindGameObjectsWithTag("Enemy").Length > 0)
        {
            yield return new WaitForSeconds(0.5f);
        }

        // Victory: Call the LevelComplete method in GameManager
        if (GameManager.instance != null)
        {
            GameManager.instance.LevelComplete();
        }
        else
        {
            Debug.LogWarning("WaveSpawner: GameManager instance not found to trigger victory!");
        }
    }

    private IEnumerator SpawnWave(int waveNumber, int enemyCount)
    {
        currentWaveCount = waveNumber;
        Debug.Log("Wave " + currentWaveCount + " starting! Spawning " + enemyCount + " enemies.");

        for (int i = 0; i < enemyCount; i++)
        {
            SpawnEnemy();
            yield return new WaitForSeconds(timeBetweenEnemies);
        }
    }

    private void SpawnEnemy()
    {
        if (enemyPrefab != null && spawnPoint != null)
        {
            Instantiate(enemyPrefab, spawnPoint.position, Quaternion.identity);
        }
        else
        {
            Debug.LogError("WaveSpawner: Enemy Prefab or Spawn Point is missing!");
        }
    }
}
