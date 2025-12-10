using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class WinUI : MonoBehaviour
{
    [Header("Buttons")]
    [SerializeField] private Button homeButton;
    [SerializeField] private Button restartButton;
    
    [Header("Score Display")]
    [SerializeField] private TextMeshProUGUI finalScoreText;
    [SerializeField] private TextMeshProUGUI finalCoinsText;
    [SerializeField] private TextMeshProUGUI timeText;
    
    void Start()
    {
        // Đăng ký event cho buttons
        if (homeButton != null)
        {
            homeButton.onClick.AddListener(OnHomeClicked);
        }
        
        if (restartButton != null)
        {
            restartButton.onClick.AddListener(OnRestartClicked);
        }
        
        // Hiển thị điểm cuối cùng
        UpdateFinalStats();
    }
    
    void OnEnable()
    {
        // Cập nhật stats mỗi khi panel được hiển thị
        UpdateFinalStats();
    }
    
    private void UpdateFinalStats()
    {
        if (ScoreManager.Instance != null)
        {
            int score = ScoreManager.Instance.GetScore();
            int coins = ScoreManager.Instance.GetTotalCoins();
            
            if (finalScoreText != null)
            {
                finalScoreText.text = $"Score: {score}";
            }
            
            if (finalCoinsText != null)
            {
                finalCoinsText.text = $"Coins: {coins}";
            }
        }
        
        // Hiển thị thời gian
        RoadLooper roadLooper = FindFirstObjectByType<RoadLooper>();
        if (roadLooper != null && timeText != null)
        {
            float time = roadLooper.GetGameTimer();
            timeText.text = $"Time: {time:F1}s";
        }
    }
    
    private void OnHomeClicked()
    {
        if (UIManager.Instance != null)
        {
            UIManager.Instance.GoToHome();
        }
    }
    
    private void OnRestartClicked()
    {
        if (UIManager.Instance != null)
        {
            UIManager.Instance.RestartGame();
        }
    }
    
    void OnDestroy()
    {
        // Hủy đăng ký events
        if (homeButton != null)
        {
            homeButton.onClick.RemoveListener(OnHomeClicked);
        }
        
        if (restartButton != null)
        {
            restartButton.onClick.RemoveListener(OnRestartClicked);
        }
    }
}
