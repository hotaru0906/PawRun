using UnityEngine;
using TMPro;

public class CustomizeController : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI skinNameText; // Text hiển thị tên skin
    
    [Header("Skin Settings")]
    private string[] skinNames = new string[] 
    { 
        "Cậu Vàng", 
        "Đóm Cẩu" 
    };
    
    private int currentSkinIndex = 0; // Index skin hiện tại
    private int selectedSkinIndex = 0; // Index skin đang được chọn (chưa apply)
    
    void Start()
    {
        // Load skin đã lưu (nếu có)
        currentSkinIndex = PlayerPrefs.GetInt("CurrentSkin", 0);
        selectedSkinIndex = currentSkinIndex;
        
        UpdateSkinDisplay();
    }
    
    // Nút Next - chuyển sang skin tiếp theo
    public void OnNextButtonClicked()
    {
        selectedSkinIndex++;
        if (selectedSkinIndex >= skinNames.Length)
        {
            selectedSkinIndex = 0; // Quay về skin đầu tiên
        }
        
        UpdateSkinDisplay();
        
        // Play sound nếu có
        if (SoundController.Instance != null)
        {
            SoundController.Instance.PlaySFX("Confirm");
        }
    }
    
    // Nút Prev - chuyển về skin trước
    public void OnPrevButtonClicked()
    {
        selectedSkinIndex--;
        if (selectedSkinIndex < 0)
        {
            selectedSkinIndex = skinNames.Length - 1; // Quay về skin cuối
        }
        
        UpdateSkinDisplay();
        
        // Play sound nếu có
        if (SoundController.Instance != null)
        {
            SoundController.Instance.PlaySFX("Confirm");
        }
    }
    
    // Nút Apply - áp dụng skin đã chọn
    public void OnApplyButtonClicked()
    {
        currentSkinIndex = selectedSkinIndex;
        
        // Lưu skin đã chọn
        PlayerPrefs.SetInt("CurrentSkin", currentSkinIndex);
        PlayerPrefs.Save();
        
        Debug.Log($"Đã áp dụng skin: {skinNames[currentSkinIndex]}");
        
        // Play sound nếu có
        if (SoundController.Instance != null)
        {
            SoundController.Instance.PlaySFX("Confirm");
        }
        
        // TODO: Áp dụng skin vào player model (sẽ làm sau)
    }
    
    // Cập nhật text hiển thị tên skin
    void UpdateSkinDisplay()
    {
        if (skinNameText != null)
        {
            skinNameText.text = skinNames[selectedSkinIndex];
        }
    }
    
    // Public method để lấy skin hiện tại (dùng cho Player)
    public int GetCurrentSkinIndex()
    {
        return PlayerPrefs.GetInt("CurrentSkin", 0);
    }
    
    public string GetCurrentSkinName()
    {
        int index = GetCurrentSkinIndex();
        if (index >= 0 && index < skinNames.Length)
        {
            return skinNames[index];
        }
        return skinNames[0];
    }
}
