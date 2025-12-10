using UnityEngine;
using UnityEngine.Events;

public class FinishLine : MonoBehaviour
{
    public UnityAction onFinishReached;
    
    private bool triggered = false;

    void OnTriggerEnter(Collider other)
    {
        if (triggered) return;
        
        if (other.CompareTag("Player"))
        {
            triggered = true;
            Debug.Log("\u2605\u2605\u2605 FINISH LINE REACHED! \u2605\u2605\u2605");
            
            // Gọi callback (RoadLooper)
            onFinishReached?.Invoke();
            
            // Hiển thị Win UI
            if (UIManager.Instance != null)
            {
                UIManager.Instance.ShowWinUI();
            }
        }
    }
}
