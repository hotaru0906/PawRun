using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    
    [Header("Current Skin")]
    private int currentSkinIndex = 0;
    
    void Awake()
    {
        // Singleton pattern
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Giữ lại khi chuyển scene
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    void Start()
    {
        // Load skin đã lưu
        LoadCurrentSkin();
    }
    
    // Load skin từ PlayerPrefs
    void LoadCurrentSkin()
    {
        currentSkinIndex = PlayerPrefs.GetInt("CurrentSkin", 0);
        Debug.Log($"GameManager loaded skin: {currentSkinIndex}");
    }
    
    // Callback khi skin thay đổi từ CustomizeController
    public void OnSkinChanged(int newSkinIndex)
    {
        currentSkinIndex = newSkinIndex;
        Debug.Log($"GameManager skin changed to: {currentSkinIndex}");
    }
    
    // Public method để các script khác lấy skin hiện tại
    public int GetCurrentSkinIndex()
    {
        return currentSkinIndex;
    }
}
