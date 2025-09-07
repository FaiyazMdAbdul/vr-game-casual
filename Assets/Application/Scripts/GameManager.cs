using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class GameManager : MonoBehaviour
{
    [Header("Game Settings")]
    public float sessionDuration = 120f;
    public float difficultyRampTime = 30f;
    
    [Header("Obstacle Settings")]
    public GameObject[] obstaclePrefabs;
    public Transform[] spawnPoints;
    public float obstacleSpeed = 5f;
    public float minSpawnInterval = 0.5f;
    public float maxSpawnInterval = 2f;
    
    [Header("Scoring")]
    public int baseScore = 10;
    public int penalty = -5;
    public int comboMultiplier = 2;
    public int comboThreshold = 3;
    
    public float gameTimer;
    private int currentScore;
    private int consecutiveClears;
    private float nextSpawnTime;
    private bool gameActive;
    
    public static GameManager Instance;
    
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
        StartGame();
    }
    
    private void Update()
    {
        if (!gameActive) return;
        
        gameTimer += Time.deltaTime;
        
        if (gameTimer >= sessionDuration)
        {
            EndGame();
            return;
        }
        
        if (Time.time >= nextSpawnTime)
        {
            SpawnObstacle();
            ScheduleNextSpawn();
        }
    }
    
    public void StartGame()
    {
        gameActive = true;
        gameTimer = 0f;
        currentScore = 0;
        consecutiveClears = 0;
        ScheduleNextSpawn();
        UIManager.Instance?.UpdateScore(currentScore);
    }
    
    public void EndGame()
    {
        gameActive = false;
        UIManager.Instance?.ShowEndScreen(currentScore);
    }
    
    private void SpawnObstacle()
    {
        if (obstaclePrefabs.Length == 0 || spawnPoints.Length == 0) return;
        
        GameObject obstaclePrefab = obstaclePrefabs[Random.Range(0, obstaclePrefabs.Length)];
        Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];
        
        GameObject obstacle = Instantiate(obstaclePrefab, spawnPoint.position, spawnPoint.rotation);
        
        float currentSpeed = obstacleSpeed * (1 + (gameTimer / difficultyRampTime));
        obstacle.GetComponent<Obstacle>()?.Initialize(currentSpeed);
    }
    
    private void ScheduleNextSpawn()
    {
        float difficultyFactor = Mathf.Clamp01(gameTimer / difficultyRampTime);
        float spawnInterval = Mathf.Lerp(maxSpawnInterval, minSpawnInterval, difficultyFactor);
        nextSpawnTime = Time.time + spawnInterval;
    }
    
    public void ObstacleCleared()
    {
        consecutiveClears++;
        int scoreToAdd = baseScore;
        
        if (consecutiveClears >= comboThreshold)
        {
            scoreToAdd *= comboMultiplier;
        }
        
        currentScore += scoreToAdd;
        UIManager.Instance?.UpdateScore(currentScore);
        UIManager.Instance?.ShowCombo(consecutiveClears);
    }
    
    public void ObstacleHit()
    {
        consecutiveClears = 0;
        currentScore += penalty;
        currentScore = Mathf.Max(0, currentScore);
        UIManager.Instance?.UpdateScore(currentScore);
    }
}