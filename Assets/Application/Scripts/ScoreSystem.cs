using UnityEngine;

public class ScoreSystem : MonoBehaviour
{
    [Header("Score Settings")]
    public int baseScore = 10;
    public int penalty = -5;
    public int[] comboMultipliers = { 1, 1, 2, 3, 4, 5 };
    public int maxComboLevel = 5;
    
    private int currentScore = 0;
    private int consecutiveClears = 0;
    private int obstaclesCleared = 0;
    private int obstaclesHit = 0;
    private float sessionStartTime;
    
    public static ScoreSystem Instance;
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    private void Start()
    {
        ResetScore();
    }
    
    public void ResetScore()
    {
        currentScore = 0;
        consecutiveClears = 0;
        obstaclesCleared = 0;
        obstaclesHit = 0;
        sessionStartTime = Time.time;
    }
    
    public void AddScore(int points)
    {
        currentScore = Mathf.Max(0, currentScore + points);
        UIManager.Instance?.UpdateScore(currentScore);
    }
    
    public void ObstacleCleared()
    {
        obstaclesCleared++;
        consecutiveClears++;
        
        int scoreToAdd = baseScore;
        int comboLevel = Mathf.Min(consecutiveClears, maxComboLevel);
        
        if (comboLevel < comboMultipliers.Length)
        {
            scoreToAdd *= comboMultipliers[comboLevel];
        }
        
        AddScore(scoreToAdd);
        
        if (consecutiveClears >= 3)
        {
            UIManager.Instance?.ShowCombo(consecutiveClears);
        }
    }
    
    public void ObstacleHit()
    {
        obstaclesHit++;
        consecutiveClears = 0;
        AddScore(penalty);
        UIManager.Instance?.HideCombo();
    }
    
    public GameStats GetGameStats()
    {
        return new GameStats
        {
            finalScore = currentScore,
            obstaclesCleared = obstaclesCleared,
            obstaclesHit = obstaclesHit,
            maxCombo = GetMaxComboAchieved(),
            sessionDuration = Time.time - sessionStartTime,
            accuracy = GetAccuracy()
        };
    }
    
    private int GetMaxComboAchieved()
    {
        return consecutiveClears;
    }
    
    private float GetAccuracy()
    {
        int totalObstacles = obstaclesCleared + obstaclesHit;
        if (totalObstacles == 0) return 0f;
        
        return (float)obstaclesCleared / totalObstacles * 100f;
    }
    
    public int GetCurrentScore() => currentScore;
    public int GetConsecutiveClears() => consecutiveClears;
}

[System.Serializable]
public struct GameStats
{
    public int finalScore;
    public int obstaclesCleared;
    public int obstaclesHit;
    public int maxCombo;
    public float sessionDuration;
    public float accuracy;
}