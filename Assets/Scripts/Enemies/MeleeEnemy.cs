using UnityEngine;

public class MeleeEnemy : Enemy
{
    protected override void HandleBehaviour()
    {
        float distance =
            Vector3.Distance(transform.position,
            playerTarget.position);

        if (distance > attackRange)
        {
            MoveTowardPlayer();
        }
        else
        {
            AttackPlayer();
        }
    }

    private void AttackPlayer()
    {
        if (!CanAttack())
            return;

        lastAttackTime = Time.time;

        PlayerHealth player =
            FindFirstObjectByType<PlayerHealth>();

        if (player != null)
        {
            player.TakeDamage(damage);
        }
    }
}