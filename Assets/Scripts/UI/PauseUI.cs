using UnityEngine;
using UnityEngine.UI;

public class PauseUI : MonoBehaviour
{
    [Header("Buttons")]
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button homeButton;
    
    void Start()
    {
        // Đăng ký event cho buttons
        if (resumeButton != null)
        {
            resumeButton.onClick.AddListener(OnResumeClicked);
        }
        
        if (homeButton != null)
        {
            homeButton.onClick.AddListener(OnHomeClicked);
        }
    }
    
    private void OnResumeClicked()
    {
        if (UIManager.Instance != null)
        {
            UIManager.Instance.ResumeGame();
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
        if (resumeButton != null)
        {
            resumeButton.onClick.RemoveListener(OnResumeClicked);
        }
        
        if (homeButton != null)
        {
            homeButton.onClick.RemoveListener(OnHomeClicked);
        }
    }
}
