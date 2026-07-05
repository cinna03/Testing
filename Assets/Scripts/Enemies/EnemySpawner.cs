using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Enemy Prefabs")]
    [SerializeField] private GameObject meleeEnemyPrefab;
    [SerializeField] private GameObject shooterEnemyPrefab;

    [Header("Spawn Points")]
    [SerializeField] private Transform[] spawnPoints;

    [Header("Spawn Settings")]
    [SerializeField] private float easySpawnInterval = 3f;
    [SerializeField] private float hardSpawnInterval = 1.8f;
    [SerializeField] private int maxActiveEnemies = 8;

    private Coroutine spawnRoutine;
    private readonly List<GameObject> activeEnemies = new List<GameObject>();

    public void BeginSpawning()
    {
        StopSpawning();

        spawnRoutine = StartCoroutine(SpawnLoop());
    }

    public void StopSpawning()
    {
        if (spawnRoutine != null)
        {
            StopCoroutine(spawnRoutine);
            spawnRoutine = null;
        }
    }

    private IEnumerator SpawnLoop()
    {
        while (GameManager.Instance.CurrentState == GameState.Playing)
        {
            activeEnemies.RemoveAll(enemy => enemy == null || !enemy.activeInHierarchy);

            if (activeEnemies.Count < maxActiveEnemies)
            {
                SpawnEnemy();
            }

            yield return new WaitForSeconds(GetSpawnInterval());
        }
    }

    private void SpawnEnemy()
    {
        if (spawnPoints.Length == 0)
            return;

        Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];

        GameObject prefabToSpawn =
            Random.value < 0.7f
            ? meleeEnemyPrefab
            : shooterEnemyPrefab;

        GameObject enemy =
            Instantiate(prefabToSpawn,
            spawnPoint.position,
            spawnPoint.rotation);

        activeEnemies.Add(enemy);
    }

    public void ClearEnemies()
    {
        foreach (GameObject enemy in activeEnemies)
        {
            if (enemy != null)
            {
                Destroy(enemy);
            }
        }

        activeEnemies.Clear();
    }

    private float GetSpawnInterval()
    {
        return GameManager.Instance.DifficultyMode == DifficultyMode.Hard
            ? hardSpawnInterval
            : easySpawnInterval;
    }
}