using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private int maxHealth = 100;

    private int currentHealth;

    public int CurrentHealth => currentHealth;

    private void Start()
    {
        currentHealth = maxHealth;
        UIManager.Instance.UpdateHUD();
    }

    public void TakeDamage(int amount)
    {
        if (GameManager.Instance.CurrentState != GameState.Playing)
            return;

        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        UIManager.Instance.UpdateHUD();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void ResetHealth()
    {
        currentHealth = maxHealth;
        UIManager.Instance.UpdateHUD();
    }

    private void Die()
    {
        AudioManager.Instance.PlayPlayerDeath();
        GameManager.Instance.EndGame();
    }
}