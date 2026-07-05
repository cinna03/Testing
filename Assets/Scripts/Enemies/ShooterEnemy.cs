using UnityEngine;

public class ShooterEnemy : Enemy
{
    [SerializeField] private float shootingDistance = 4f;
    [SerializeField] private Transform firePoint;
    [SerializeField] private int projectileDamage = 15;

    protected override void HandleBehaviour()
    {
        float distance =
            Vector3.Distance(transform.position,
            playerTarget.position);

        if (distance > shootingDistance)
        {
            MoveTowardPlayer();
        }
        else
        {
            ShootPlayer();
        }
    }

    private void ShootPlayer()
    {
        if (!CanAttack())
            return;

        lastAttackTime = Time.time;

        if (ObjectPoolManager.Instance == null)
            return;

        GameObject bullet =
            ObjectPoolManager.Instance.GetEnemyBullet();

        if (bullet == null)
            return;

        Vector3 spawnPos =
            firePoint != null
            ? firePoint.position
            : transform.position + transform.forward;

        Vector3 direction =
            (playerTarget.position - spawnPos).normalized;

        Projectile projectile =
            bullet.GetComponent<Projectile>();

        if (projectile != null)
        {
            projectile.Fire(
                spawnPos,
                direction,
                projectileDamage,
                true);
        }
    }
}