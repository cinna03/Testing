using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("Panels")]
    [SerializeField] private GameObject placementPanel;
    [SerializeField] private GameObject startPanel;
    [SerializeField] private GameObject hudPanel;
    [SerializeField] private GameObject endPanel;
    [SerializeField] private GameObject leaderboardPanel;

    [Header("HUD Text")]
    [SerializeField] private TMP_Text healthText;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text timeText;

    [Header("End Panel Text")]
    [SerializeField] private TMP_Text finalScoreText;
    [SerializeField] private TMP_Text enemiesDefeatedText;
    [SerializeField] private TMP_Text timeSurvivedText;

    [Header("Leaderboard Text")]
    [SerializeField] private TMP_Text leaderboardText;

    [Header("Player Reference")]
    [SerializeField] private PlayerHealth playerHealth;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void ShowPlacementMessage()
    {
        HideAllPanels();

        if (placementPanel != null)
            placementPanel.SetActive(true);
    }

    public void ShowStartPanel()
    {
        HideAllPanels();

        if (startPanel != null)
            startPanel.SetActive(true);
    }

    public void ShowHUDPanel()
    {
        HideAllPanels();

        if (hudPanel != null)
            hudPanel.SetActive(true);

        UpdateHUD();
    }

    public void ShowEndPanel()
    {
        HideAllPanels();

        if (endPanel != null)
            endPanel.SetActive(true);

        if (GameManager.Instance != null)
        {
            finalScoreText.text = "Final Score: " + GameManager.Instance.Score;
            enemiesDefeatedText.text = "Enemies Defeated: " + GameManager.Instance.EnemiesDefeated;
            timeSurvivedText.text = "Time Survived: " + Mathf.RoundToInt(GameManager.Instance.TimeSurvived) + "s";
        }
    }

    public void ShowLeaderboardPanel()
    {
        HideAllPanels();

        if (leaderboardPanel != null)
            leaderboardPanel.SetActive(true);

        if (leaderboardText != null)
            leaderboardText.text = LeaderboardManager.Instance.GetLeaderboardText();
    }

    public void UpdateHUD()
    {
        if (GameManager.Instance == null)
            return;

        if (scoreText != null)
            scoreText.text = "Score: " + GameManager.Instance.Score;

        if (timeText != null)
            timeText.text = "Time: " + Mathf.CeilToInt(GameManager.Instance.TimeRemaining);

        if (healthText != null && playerHealth != null)
            healthText.text = "HP: " + playerHealth.CurrentHealth;
    }

    public void OnStartButtonPressed()
    {
        AudioManager.Instance.PlayUISound();
        GameManager.Instance.StartGame();
    }

    public void OnRestartButtonPressed()
    {
        AudioManager.Instance.PlayUISound();
        GameManager.Instance.RestartGame();
    }

    public void OnMainMenuButtonPressed()
    {
        AudioManager.Instance.PlayUISound();
        GameManager.Instance.ReturnToMainMenu();
    }

    public void OnLeaderboardButtonPressed()
    {
        AudioManager.Instance.PlayUISound();
        ShowLeaderboardPanel();
    }

    public void OnBackButtonPressed()
    {
        AudioManager.Instance.PlayUISound();
        ShowStartPanel();
    }

    public void OnDifficultyChanged(int index)
    {
        GameManager.Instance.SetDifficulty(index);
    }

    private void HideAllPanels()
    {
        if (placementPanel != null) placementPanel.SetActive(false);
        if (startPanel != null) startPanel.SetActive(false);
        if (hudPanel != null) hudPanel.SetActive(false);
        if (endPanel != null) endPanel.SetActive(false);
        if (leaderboardPanel != null) leaderboardPanel.SetActive(false);
    }
}