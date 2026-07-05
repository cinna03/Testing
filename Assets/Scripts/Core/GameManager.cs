using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Game Settings")]
    [SerializeField] private float easyGameDuration = 60f;
    [SerializeField] private float hardGameDuration = 45f;

    [Header("Runtime Data")]
    [SerializeField] private GameState currentState = GameState.Start;
    [SerializeField] private DifficultyMode difficultyMode = DifficultyMode.Easy;

    private float timeRemaining;
    private float timeSurvived;
    private int score;
    private int enemiesDefeated;
    private Transform gameWorldTransform;

    public GameState CurrentState => currentState;
    public DifficultyMode DifficultyMode => difficultyMode;
    public float TimeRemaining => timeRemaining;
    public float TimeSurvived => timeSurvived;
    public int Score => score;
    public int EnemiesDefeated => enemiesDefeated;
    public Transform GameWorldTransform => gameWorldTransform;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        currentState = GameState.Start;
        score = 0;
        enemiesDefeated = 0;
        timeSurvived = 0f;
        timeRemaining = GetGameDuration();

        UIManager.Instance.ShowPlacementMessage();
    }

    private void Update()
    {
        if (currentState != GameState.Playing)
            return;

        timeRemaining -= Time.deltaTime;
        timeSurvived += Time.deltaTime;

        if (timeRemaining <= 0f)
        {
            timeRemaining = 0f;
            EndGame();
        }

        UIManager.Instance.UpdateHUD();
    }

    public void SetGameWorld(Transform worldTransform)
    {
        gameWorldTransform = worldTransform;
    }

    public void SetDifficulty(int difficultyIndex)
    {
        difficultyMode = difficultyIndex == 0 ? DifficultyMode.Easy : DifficultyMode.Hard;
        timeRemaining = GetGameDuration();
    }

    public void StartGame()
    {
        if (gameWorldTransform == null)
        {
            UIManager.Instance.ShowPlacementMessage();
            return;
        }

        score = 0;
        enemiesDefeated = 0;
        timeSurvived = 0f;
        timeRemaining = GetGameDuration();

        currentState = GameState.Playing;

        UIManager.Instance.ShowHUDPanel();
        EnemySpawner spawner = FindFirstObjectByType<EnemySpawner>();

        if (spawner != null)
        {
            spawner.BeginSpawning();
        }
    }

    public void AddScore(int amount)
    {
        score += amount;
        UIManager.Instance.UpdateHUD();
    }

    public void RegisterEnemyDefeated()
    {
        enemiesDefeated++;
        AddScore(10);
    }

    public void EndGame()
    {
        if (currentState == GameState.Ended)
            return;

        currentState = GameState.Ended;

        EnemySpawner spawner = FindFirstObjectByType<EnemySpawner>();
        if (spawner != null)
        {
            spawner.StopSpawning();
            spawner.ClearEnemies();
        }

        Projectile[] projectiles = FindObjectsByType<Projectile>(FindObjectsSortMode.None);
        foreach (Projectile projectile in projectiles)
        {
            projectile.gameObject.SetActive(false);
        }

        LeaderboardManager.Instance.SaveSession(score, enemiesDefeated, timeSurvived);

        UIManager.Instance.ShowEndPanel();
    }

    public void RestartGame()
    {
        currentState = GameState.Start;
        score = 0;
        enemiesDefeated = 0;
        timeSurvived = 0f;
        timeRemaining = GetGameDuration();

        EnemySpawner spawner = FindFirstObjectByType<EnemySpawner>();
        if (spawner != null)
        {
            spawner.ClearEnemies();
        }

        UIManager.Instance.ShowStartPanel();
    }

    public void ReturnToMainMenu()
    {
        RestartGame();
    }

    private float GetGameDuration()
    {
        return difficultyMode == DifficultyMode.Easy ? easyGameDuration : hardGameDuration;
    }
}