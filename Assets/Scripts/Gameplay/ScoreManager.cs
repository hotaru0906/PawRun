using UnityEngine;
using UnityEngine.Events;

public class ScoreManager : MonoBehaviour
{
    [Header("Score Settings")]
    [SerializeField] private float baseScorePerSecond = 10f; // Điểm cơ bản mỗi giây
    [SerializeField] private int coinValue = 50; // Điểm khi nhặt coin
    
    private float currentScore = 0f;
    private float scoreMultiplier = 1f; // Hệ số nhân từ tốc độ
    private bool isPaused = false;
    
    // Events
    public UnityEvent<int> OnScoreChanged; // Gửi score hiện tại
    public UnityEvent<int> OnCoinCollected; // Gửi số coin đã nhặt
    
    private int totalCoins = 0;
    
    // Singleton
    public static ScoreManager Instance { get; private set; }
    
    void Awake()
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
    
    void Update()
    {
        if (isPaused) return;
        
        // Tăng điểm theo thời gian
        AddScore(baseScorePerSecond * scoreMultiplier * Time.deltaTime);
    }
    
    public void AddScore(float points)
    {
        currentScore += points;
        OnScoreChanged?.Invoke(Mathf.RoundToInt(currentScore));
    }
    
    public void CollectCoin()
    {
        totalCoins++;
        AddScore(coinValue);
        OnCoinCollected?.Invoke(totalCoins);
        Debug.Log($"Coin collected! Total coins: {totalCoins}, Score: {Mathf.RoundToInt(currentScore)}");
    }
    
    public void UpdateScoreMultiplier(float currentSpeed, float baseSpeed)
    {
        // Tốc độ tăng = hệ số nhân tăng
        scoreMultiplier = currentSpeed / baseSpeed;
    }
    
    public int GetScore() => Mathf.RoundToInt(currentScore);
    public int GetTotalCoins() => totalCoins;
    public float GetScoreMultiplier() => scoreMultiplier;
    
    public void ResetScore()
    {
        currentScore = 0f;
        totalCoins = 0;
        scoreMultiplier = 1f;
        OnScoreChanged?.Invoke(0);
        OnCoinCollected?.Invoke(0);
    }
    
    public void StopScoring()
    {
        isPaused = true;
        Debug.Log("Score counting stopped!");
    }
    
    public void ResumeScoring()
    {
        isPaused = false;
        Debug.Log("Score counting resumed!");
    }
}
