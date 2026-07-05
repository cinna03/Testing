using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Source")]
    [SerializeField] private AudioSource sfxSource;

    [Header("Gameplay Sounds")]
    [SerializeField] private AudioClip playerShootClip;
    [SerializeField] private AudioClip playerDeathClip;
    [SerializeField] private AudioClip enemySpawnClip;
    [SerializeField] private AudioClip enemyShootClip;
    [SerializeField] private AudioClip enemyDamageClip;
    [SerializeField] private AudioClip uiClip;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void PlayPlayerShoot()
    {
        PlayClip(playerShootClip);
    }

    public void PlayPlayerDeath()
    {
        PlayClip(playerDeathClip);
    }

    public void PlayEnemySpawn()
    {
        PlayClip(enemySpawnClip);
    }

    public void PlayEnemyShoot()
    {
        PlayClip(enemyShootClip);
    }

    public void PlayEnemyDamage()
    {
        PlayClip(enemyDamageClip);
    }

    public void PlayUISound()
    {
        PlayClip(uiClip);
    }

    private void PlayClip(AudioClip clip)
    {
        if (clip == null || sfxSource == null)
            return;

        sfxSource.PlayOneShot(clip);
    }
}