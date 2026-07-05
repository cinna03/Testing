using System.Collections.Generic;
using UnityEngine;

public class ObjectPoolManager : MonoBehaviour
{
    public static ObjectPoolManager Instance { get; private set; }

    [Header("Player Bullet Pool")]
    [SerializeField] private GameObject playerBulletPrefab;
    [SerializeField] private int playerBulletPoolSize = 30;

    [Header("Enemy Bullet Pool")]
    [SerializeField] private GameObject enemyBulletPrefab;
    [SerializeField] private int enemyBulletPoolSize = 20;

    private readonly Queue<GameObject> playerBulletPool = new Queue<GameObject>();
    private readonly Queue<GameObject> enemyBulletPool = new Queue<GameObject>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        CreatePool(playerBulletPrefab, playerBulletPool, playerBulletPoolSize);
        CreatePool(enemyBulletPrefab, enemyBulletPool, enemyBulletPoolSize);
    }

    private void CreatePool(GameObject prefab, Queue<GameObject> pool, int size)
    {
        if (prefab == null)
        {
            Debug.LogWarning("Missing pool prefab.");
            return;
        }

        for (int i = 0; i < size; i++)
        {
            GameObject obj = Instantiate(prefab);
            obj.SetActive(false);
            pool.Enqueue(obj);
        }
    }

    public GameObject GetPlayerBullet()
    {
        return GetObjectFromPool(playerBulletPool);
    }

    public GameObject GetEnemyBullet()
    {
        return GetObjectFromPool(enemyBulletPool);
    }

    public void ReturnPlayerBullet(GameObject bullet)
    {
        ReturnObjectToPool(bullet, playerBulletPool);
    }

    public void ReturnEnemyBullet(GameObject bullet)
    {
        ReturnObjectToPool(bullet, enemyBulletPool);
    }

    private GameObject GetObjectFromPool(Queue<GameObject> pool)
    {
        if (pool.Count == 0)
        {
            Debug.LogWarning("Pool empty.");
            return null;
        }

        GameObject obj = pool.Dequeue();
        obj.SetActive(true);
        return obj;
    }

    private void ReturnObjectToPool(GameObject obj, Queue<GameObject> pool)
    {
        obj.SetActive(false);
        pool.Enqueue(obj);
    }
}