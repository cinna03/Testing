using UnityEngine;

public class LeaderboardManager : MonoBehaviour
{
    public static LeaderboardManager Instance { get; private set; }

    private const int MaxEntries = 5;
    private const string EntryCountKey = "Leaderboard_Entry_Count";

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void SaveSession(int score, int kills, float timeSurvived)
    {
        int count = PlayerPrefs.GetInt(EntryCountKey, 0);

        for (int i = Mathf.Min(count, MaxEntries - 1); i > 0; i--)
        {
            PlayerPrefs.SetInt(GetScoreKey(i), PlayerPrefs.GetInt(GetScoreKey(i - 1), 0));
            PlayerPrefs.SetInt(GetKillsKey(i), PlayerPrefs.GetInt(GetKillsKey(i - 1), 0));
            PlayerPrefs.SetFloat(GetTimeKey(i), PlayerPrefs.GetFloat(GetTimeKey(i - 1), 0f));
        }

        PlayerPrefs.SetInt(GetScoreKey(0), score);
        PlayerPrefs.SetInt(GetKillsKey(0), kills);
        PlayerPrefs.SetFloat(GetTimeKey(0), timeSurvived);

        count = Mathf.Clamp(count + 1, 0, MaxEntries);
        PlayerPrefs.SetInt(EntryCountKey, count);

        PlayerPrefs.Save();
    }

    public string GetLeaderboardText()
    {
        int count = PlayerPrefs.GetInt(EntryCountKey, 0);

        if (count == 0)
        {
            return "No sessions yet.";
        }

        string output = "";

        for (int i = 0; i < count; i++)
        {
            int score = PlayerPrefs.GetInt(GetScoreKey(i), 0);
            int kills = PlayerPrefs.GetInt(GetKillsKey(i), 0);
            float time = PlayerPrefs.GetFloat(GetTimeKey(i), 0f);

            output += $"{i + 1}. Score: {score} | Kills: {kills} | Time: {Mathf.RoundToInt(time)}s\n";
        }

        return output;
    }

    private string GetScoreKey(int index)
    {
        return "Leaderboard_Score_" + index;
    }

    private string GetKillsKey(int index)
    {
        return "Leaderboard_Kills_" + index;
    }

    private string GetTimeKey(int index)
    {
        return "Leaderboard_Time_" + index;
    }
}