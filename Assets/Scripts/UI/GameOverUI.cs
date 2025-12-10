using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameOverUI : MonoBehaviour
{
    [Header("Buttons")]
    [SerializeField] private Button restartButton;
    [SerializeField] private Button homeButton;
    
    [Header("Score Display")]
    [SerializeField] private TextMeshProUGUI finalScoreText;
    [SerializeField] private TextMeshProUGUI finalCoinsText;
    
    void Start()
    {
        // Đăng ký event cho buttons
        if (restartButton != null)
        {
            restartButton.onClick.AddListener(OnRestartClicked);
        }
        
        if (homeButton != null)
        {
            homeButton.onClick.AddListener(OnHomeClicked);
        }
        
        // Hiển thị điểm cuối cùng
        UpdateFinalScore();
    }
    
    void OnEnable()
    {
        // Cập nhật score mỗi khi panel được hiển thị
        UpdateFinalScore();
    }
    
    private void UpdateFinalScore()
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
    }
    
    private void OnRestartClicked()
    {
        if (UIManager.Instance != null)
        {
            UIManager.Instance.RestartGame();
        }
    }
    
    private void OnHomeClicked()
    {
        if (UIManager.Instance != null)
        {
            UIManager.Instance.GoToHome();
        }
    }
    
    void OnDestroy()
    {
        // Hủy đăng ký events
        if (restartButton != null)
        {
            restartButton.onClick.RemoveListener(OnRestartClicked);
        }
        
        if (homeButton != null)
        {
            homeButton.onClick.RemoveListener(OnHomeClicked);
        }
    }
}
