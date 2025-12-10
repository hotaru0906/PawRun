using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

/// <summary>
/// Component để thêm âm thanh cho UI Button
/// Attach script này vào Button GameObject
/// </summary>
[RequireComponent(typeof(Button))]
public class UIButtonSound : MonoBehaviour, IPointerClickHandler
{
    [Header("Sound Settings")]
    [SerializeField] private string soundName = "confirm"; // Tên sound sẽ phát
    [SerializeField] private float volumeScale = 1f; // Âm lượng (0-1)
    [SerializeField] private bool playOnClick = true; // Phát khi click
    
    private Button button;
    
    void Awake()
    {
        button = GetComponent<Button>();
    }
    
    public void OnPointerClick(PointerEventData eventData)
    {
        // Chỉ phát sound nếu button interactable và playOnClick = true
        if (playOnClick && button != null && button.interactable)
        {
            PlaySound();
        }
    }
    
    /// <summary>
    /// Phát âm thanh của button
    /// </summary>
    public void PlaySound()
    {
        if (SoundController.Instance != null && !string.IsNullOrEmpty(soundName))
        {
            SoundController.Instance.PlaySFX(soundName, volumeScale);
        }
    }
    
    /// <summary>
    /// Thay đổi sound name runtime
    /// </summary>
    public void SetSoundName(string newSoundName)
    {
        soundName = newSoundName;
    }
    
    /// <summary>
    /// Thay đổi volume scale runtime
    /// </summary>
    public void SetVolumeScale(float volume)
    {
        volumeScale = Mathf.Clamp01(volume);
    }
}
