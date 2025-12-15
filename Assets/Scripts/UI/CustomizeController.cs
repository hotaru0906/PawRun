using UnityEngine;
using TMPro;

public class CustomizeController : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI skinNameText; // Text hiển thị tên skin
    
    [Header("Skin Settings")]
    [SerializeField] private GameObject[] skinPrefabs; // Mảng chứa các prefab chó (Chó vàng, Chó đen)
    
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
        UpdateSkinPreview();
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
        UpdateSkinPreview();
        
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
        UpdateSkinPreview();
        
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
        
        // Lưu skin đã chọn vào PlayerPrefs
        PlayerPrefs.SetInt("CurrentSkin", currentSkinIndex);
        PlayerPrefs.Save();
        
        Debug.Log($"Đã áp dụng skin: {skinNames[currentSkinIndex]}");
        
        // Play sound nếu có
        if (SoundController.Instance != null)
        {
            SoundController.Instance.PlaySFX("Confirm");
        }
        
        // Notify GameManager nếu cần
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnSkinChanged(currentSkinIndex);
        }
    }
    
    // Cập nhật text hiển thị tên skin
    void UpdateSkinDisplay()
    {
        if (skinNameText != null)
        {
            skinNameText.text = skinNames[selectedSkinIndex];
        }
    }
    
    // Cập nhật preview skin (bật/tắt prefab)
    void UpdateSkinPreview()
    {
        if (skinPrefabs == null || skinPrefabs.Length == 0) return;
        
        // Tắt tất cả skin
        for (int i = 0; i < skinPrefabs.Length; i++)
        {
            if (skinPrefabs[i] != null)
            {
                skinPrefabs[i].SetActive(false);
            }
        }
        
        // Bật skin đang được chọn
        if (selectedSkinIndex >= 0 && selectedSkinIndex < skinPrefabs.Length)
        {
            if (skinPrefabs[selectedSkinIndex] != null)
            {
                skinPrefabs[selectedSkinIndex].SetActive(true);
            }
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
