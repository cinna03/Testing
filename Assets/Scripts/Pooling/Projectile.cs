using UnityEngine;

public class Projectile : MonoBehaviour
{
    [Header("Projectile Settings")]
    [SerializeField] private float speed = 12f;
    [SerializeField] private float lifetime = 3f;
    [SerializeField] private int damage = 10;
    [SerializeField] private bool isEnemyProjectile;

    private Vector3 direction;
    private float timer;

    public void Fire(Vector3 startPosition, Vector3 fireDirection, int projectileDamage, bool enemyProjectile)
    {
        transform.position = startPosition;
        direction = fireDirection.normalized;
        damage = projectileDamage;
        isEnemyProjectile = enemyProjectile;
        timer = lifetime;
        gameObject.SetActive(true);
    }

    private void Update()
    {
        transform.position += direction * speed * Time.deltaTime;
        timer -= Time.deltaTime;

        if (timer <= 0f)
        {
            ReturnToPool();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isEnemyProjectile)
        {
            PlayerHealth player = other.GetComponent<PlayerHealth>();
            if (player != null)
            {
                player.TakeDamage(damage);
                ReturnToPool();
            }
        }
        else
        {
            Enemy enemy = other.GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage);
                ReturnToPool();
            }
        }
    }

    private void ReturnToPool()
    {
        if (ObjectPoolManager.Instance == null)
        {
            gameObject.SetActive(false);
            return;
        }

        if (isEnemyProjectile)
        {
            ObjectPoolManager.Instance.ReturnEnemyBullet(gameObject);
        }
        else
        {
            ObjectPoolManager.Instance.ReturnPlayerBullet(gameObject);
        }
    }
}