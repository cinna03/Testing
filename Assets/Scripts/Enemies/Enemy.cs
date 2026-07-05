using System.Collections;
using UnityEngine;

public abstract class Enemy : MonoBehaviour
{
    [Header("Enemy Stats")]
    [SerializeField] protected int maxHealth = 30;
    [SerializeField] protected float moveSpeed = 1f;
    [SerializeField] protected int damage = 10;
    [SerializeField] protected float attackRange = 1f;
    [SerializeField] protected float attackCooldown = 1.5f;

    protected int currentHealth;
    protected Transform playerTarget;
    protected float lastAttackTime;

    public bool IsDead { get; private set; }

    protected virtual void OnEnable()
    {
        currentHealth = maxHealth;
        IsDead = false;

        if (Camera.main != null)
        {
            playerTarget = Camera.main.transform;
        }
    }

    protected virtual void Update()
    {
        if (IsDead)
            return;

        if (playerTarget == null)
            return;

        if (GameManager.Instance == null)
            return;

        if (GameManager.Instance.CurrentState != GameState.Playing)
            return;

        HandleBehaviour();
    }

    protected abstract void HandleBehaviour();

    protected void MoveTowardPlayer()
    {
        Vector3 targetPos = playerTarget.position;
        targetPos.y = transform.position.y;

        Vector3 direction =
            (targetPos - transform.position).normalized;

        transform.position +=
            direction * moveSpeed * Time.deltaTime;

        if (direction != Vector3.zero)
        {
            transform.rotation =
                Quaternion.LookRotation(direction);
        }
    }

    public virtual void TakeDamage(int amount)
    {
        if (IsDead)
            return;

        currentHealth -= amount;

        StartCoroutine(HitFlash());

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private IEnumerator HitFlash()
    {
        Renderer rend = GetComponentInChildren<Renderer>();

        if (rend == null)
            yield break;

        Color originalColor = rend.material.color;

        rend.material.color = Color.red;

        yield return new WaitForSeconds(0.1f);

        rend.material.color = originalColor;
    }

    protected virtual void Die()
    {
        IsDead = true;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.RegisterEnemyDefeated();
        }

        gameObject.SetActive(false);
    }

    protected bool CanAttack()
    {
        return Time.time >= lastAttackTime + attackCooldown;
    }
}