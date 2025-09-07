using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    [Header("UI Elements")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI comboText;
    public TextMeshProUGUI timerText;
    public GameObject endScreenPanel;
    public TextMeshProUGUI finalScoreText;
    public TextMeshProUGUI statsText;
    public Button restartButton;
    
    [Header("VR Canvas Settings")]
    public Canvas mainCanvas;
    public float canvasDistance = 2f;
    
    private Camera playerCamera;
    private bool comboVisible = false;
    private float comboHideTimer = 0f;
    private float comboDuration = 2f;
    
    public static UIManager Instance;
    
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
        playerCamera = Camera.main;
        if (playerCamera == null)
            playerCamera = FindObjectOfType<Camera>();
            
        SetupVRCanvas();
        InitializeUI();
    }
    
    private void Update()
    {
        UpdateTimer();
        HandleComboDisplay();
      //  PositionCanvasInVR();
    }
    
    private void SetupVRCanvas()
    {
        if (mainCanvas != null)
        {
            mainCanvas.renderMode = RenderMode.WorldSpace;
            mainCanvas.worldCamera = playerCamera;
        }
    }
    
    private void PositionCanvasInVR()
    {
        if (mainCanvas != null && playerCamera != null)
        {
            Vector3 targetPosition = playerCamera.transform.position + playerCamera.transform.forward * canvasDistance;
            targetPosition.y = playerCamera.transform.position.y;
            
            mainCanvas.transform.position = Vector3.Lerp(mainCanvas.transform.position, targetPosition, Time.deltaTime * 2f);
            mainCanvas.transform.LookAt(playerCamera.transform);
        }
    }
    
    private void InitializeUI()
    {
        if (endScreenPanel != null)
            endScreenPanel.SetActive(false);
            
        if (comboText != null)
            comboText.gameObject.SetActive(false);
            
        if (restartButton != null)
            restartButton.onClick.AddListener(RestartGame);
            
        UpdateScore(0);
    }
    
    public void UpdateScore(int score)
    {
        if (scoreText != null)
            scoreText.text = $"Score: {score:N0}";
    }
    
    public void ShowCombo(int comboCount)
    {
        if (comboText != null)
        {
            comboText.gameObject.SetActive(true);
            comboText.text = $"COMBO x{comboCount}!";
            comboText.color = GetComboColor(comboCount);
            comboVisible = true;
            comboHideTimer = comboDuration;
        }
    }
    
    public void HideCombo()
    {
        if (comboText != null)
        {
            comboText.gameObject.SetActive(false);
            comboVisible = false;
        }
    }
    
    private Color GetComboColor(int comboCount)
    {
        if (comboCount >= 5) return Color.magenta;
        if (comboCount >= 4) return Color.red;
        if (comboCount >= 3) return Color.yellow;
        return Color.white;
    }
    
    private void HandleComboDisplay()
    {
        if (comboVisible)
        {
            comboHideTimer -= Time.deltaTime;
            if (comboHideTimer <= 0f)
            {
                HideCombo();
            }
        }
    }
    
    private void UpdateTimer()
    {
        if (timerText != null && GameManager.Instance != null)
        {
            float remainingTime = GameManager.Instance.sessionDuration - GameManager.Instance.gameTimer;
            remainingTime = Mathf.Max(0f, remainingTime);
            
            int minutes = Mathf.FloorToInt(remainingTime / 60f);
            int seconds = Mathf.FloorToInt(remainingTime % 60f);
            
            timerText.text = $"{minutes:00}:{seconds:00}";
        }
    }
    
    public void ShowEndScreen(int finalScore)
    {
        if (endScreenPanel != null)
        {
            endScreenPanel.SetActive(true);
            
            if (finalScoreText != null)
                finalScoreText.text = $"Final Score: {finalScore:N0}";
                
            if (statsText != null && ScoreSystem.Instance != null)
            {
                GameStats stats = ScoreSystem.Instance.GetGameStats();
                statsText.text = $"Obstacles Cleared: {stats.obstaclesCleared}\n" +
                               $"Obstacles Hit: {stats.obstaclesHit}\n" +
                               $"Max Combo: {stats.maxCombo}\n" +
                               $"Accuracy: {stats.accuracy:F1}%";
            }
        }
    }
    
    private void RestartGame()
    {
        if (endScreenPanel != null)
            endScreenPanel.SetActive(false);
            
        GameManager.Instance?.StartGame();
        ScoreSystem.Instance?.ResetScore();
    }
}