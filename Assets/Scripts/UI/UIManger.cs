using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class UIManager : MonoBehaviour
{
    [Header("UI Panels")]
    [SerializeField] private CanvasGroup pausePanel;
    [SerializeField] private CanvasGroup gameOverPanel;
    [SerializeField] private CanvasGroup winPanel;
    
    [Header("VFX Components")]
    [SerializeField] private UIVFX pauseVFX;
    [SerializeField] private UIVFX gameOverVFX;
    [SerializeField] private UIVFX winVFX;
    
    [Header("Scene Transition")]
    [SerializeField] private LogoSceneTransition logoTransition;
    [SerializeField] private string homeSceneName = "MainMenu";
    [SerializeField] private string gameSceneName = "GameScene";
    
    [Header("Settings")]
    [SerializeField] private float gameOverDelay = 2f;
    
    private bool isPaused = false;
    private bool isGameEnded = false;
    private bool isGameStarted = false;
    
    public static UIManager Instance { get; private set; }
    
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
    
    void Start()
    {
        // Đăng ký event từ Player
        Player player = FindFirstObjectByType<Player>();
        if (player != null)
        {
            player.OnGameOver.AddListener(OnPlayerDeath);
            Debug.Log("UIManager: Player event registered successfully!");
        }
        else
        {
            Debug.LogWarning("UIManager: Player not found! GameOver UI won't work.");
        }
        
        // Nếu có logo transition, pause game cho đến khi animation xong
        if (logoTransition != null && logoTransition.autoPlayReverseOnStart)
        {
            PauseGameForTransition();
            logoTransition.OnReverseTransitionComplete += OnTransitionComplete;
        }
        else
        {
            // Không có transition, bắt đầu luôn
            isGameStarted = true;
        }
    }
    
    void Update()
    {
        // Xử lý input ESC để pause/resume
        if (Input.GetKeyDown(KeyCode.Escape) && !isGameEnded)
        {
            if (isPaused)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
        }
    }
    
    // ==================== PAUSE SYSTEM ====================
    
    public void PauseGame()
    {
        if (isGameEnded) return;
        
        isPaused = true;
        Time.timeScale = 0f;
        
        if (pausePanel != null)
        {
            pauseVFX?.FadeInUI();
        }
    }
    
    public void ResumeGame()
    {
        if (isGameEnded) return;
        
        isPaused = false;
        Time.timeScale = 1f;
        
        if (pauseVFX != null)
        {
            pauseVFX.FadeOutUI();
            StartCoroutine(HidePanelAfterDelay(pausePanel, pauseVFX.FadeOutDuration));
        }
    }
    
    // ==================== GAME OVER SYSTEM ====================
    
    private void OnPlayerDeath()
    {
        Debug.Log("UIManager: OnPlayerDeath called!");
        
        if (isGameEnded)
        {
            Debug.Log("UIManager: Game already ended, skipping GameOver UI");
            return;
        }
        
        isGameEnded = true;
        if (SoundController.Instance != null)
        {
            SoundController.Instance.PlaySFX("dogcry");
        }
        StartCoroutine(ShowGameOverWithDelay());
    }
    
    private IEnumerator ShowGameOverWithDelay()
    {
        Debug.Log($"UIManager: Waiting {gameOverDelay} seconds before showing GameOver UI...");
        
        // Đợi enemy đi đến player
        yield return new WaitForSeconds(gameOverDelay);
        
        Debug.Log("UIManager: Showing GameOver UI now!");
        //Time.timeScale = 0f;
        
        if (gameOverPanel != null)
        {
            if (gameOverVFX != null)
            {
                gameOverVFX.FadeInUI();
                Debug.Log("UIManager: GameOver VFX triggered!");
            }
            else
            {
                Debug.LogWarning("UIManager: gameOverVFX is null!");
            }
        }
        else
        {
            Debug.LogWarning("UIManager: gameOverPanel is null!");
        }
    }
    
    public void RestartGame()
    {
        Time.timeScale = 1f;
        
        if (logoTransition != null && logoTransition.IsReadyForTransition())
        {
            logoTransition.TransitionToScene(gameSceneName);
        }
        else
        {
            SceneManager.LoadScene(gameSceneName);
        }
    }
    
    // ==================== WIN SYSTEM ====================
    
    public void ShowWinUI()
    {
        if (isGameEnded) return;
        
        isGameEnded = true;
        //Time.timeScale = 0f;
        
        if (winPanel != null)
        {
            winVFX?.FadeInUI();
        }
    }
    
    // ==================== SCENE NAVIGATION ====================
    
    public void GoToHome()
    {
        Time.timeScale = 1f;
        
        if (logoTransition != null && logoTransition.IsReadyForTransition())
        {
            logoTransition.TransitionToScene(homeSceneName);
        }
        else
        {
            SceneManager.LoadScene(homeSceneName);
        }
    }
    
    // ==================== HELPER METHODS ====================
    
    private void PauseGameForTransition()
    {
        // Pause tất cả game systems trong khi logo transition
        Time.timeScale = 0f;
        isGameStarted = false;
        
        // Pause RoadLooper
        RoadLooper roadLooper = FindFirstObjectByType<RoadLooper>();
        if (roadLooper != null)
        {
            roadLooper.PauseGame();
        }
        
        // Pause ScoreManager
        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.StopScoring();
        }
    }
    
    private void OnTransitionComplete()
    {
        // Resume game sau khi logo transition xong
        Time.timeScale = 1f;
        isGameStarted = true;
        
        // Resume RoadLooper
        RoadLooper roadLooper = FindFirstObjectByType<RoadLooper>();
        if (roadLooper != null)
        {
            roadLooper.ResumeGame();
        }
        
        // Resume ScoreManager
        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.ResumeScoring();
        }
        
        Debug.Log("Game started after transition!");
    }

    
    private void HidePanel(CanvasGroup panel)
    {
        if (panel == null) return;
        
        panel.alpha = 0f;
        panel.interactable = false;
        panel.blocksRaycasts = false;
    }
    
    private IEnumerator HidePanelAfterDelay(CanvasGroup panel, float delay)
    {
        yield return new WaitForSecondsRealtime(delay);
        HidePanel(panel);
    }
    
    public bool IsPaused() => isPaused;
    public bool IsGameEnded() => isGameEnded;
    
    void OnDestroy()
    {
        // Reset time scale
        Time.timeScale = 1f;
    }
}
