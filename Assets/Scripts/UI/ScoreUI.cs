using UnityEngine;
using TMPro;

public class ScoreUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI coinText;
    [SerializeField] private TextMeshProUGUI boostText;

    void Start()
    {
        // Đăng ký event từ ScoreManager
        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.OnScoreChanged.AddListener(UpdateScore);
            ScoreManager.Instance.OnCoinCountChanged.AddListener(UpdateCoinCount);
            ScoreManager.Instance.OnBoostCountChanged.AddListener(UpdateBoostCount);
        }
        
        // Hiển thị ban đầu
        UpdateScore(0);
        UpdateCoinCount(0);
        UpdateBoostCount(0);
    }

    void UpdateScore(int score)
    {
        if (scoreText != null)
        {
            scoreText.text = score.ToString();
        }
    }
    
    void UpdateCoinCount(int count)
    {
        if (coinText != null)
        {
            coinText.text = count.ToString();
        }
    }
    
    void UpdateBoostCount(int count)
    {
        if (boostText != null)
        {
            boostText.text = count.ToString();
        }
    }

    void OnDestroy()
    {
        // Hủy đăng ký event
        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.OnScoreChanged.RemoveListener(UpdateScore);
            ScoreManager.Instance.OnCoinCountChanged.RemoveListener(UpdateCoinCount);
            ScoreManager.Instance.OnBoostCountChanged.RemoveListener(UpdateBoostCount);
        }
    }
}
