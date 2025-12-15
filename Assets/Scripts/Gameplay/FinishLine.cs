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
            Debug.Log("★★★ FINISH LINE REACHED! ★★★");
            
            // Gọi callback (RoadLooper)
            onFinishReached?.Invoke();
            
            // Bắt đầu ending sequence
            EndingController endingController = FindFirstObjectByType<EndingController>();
            if (endingController != null)
            {
                endingController.StartEndingSequence();
            }
        }
    }
}
