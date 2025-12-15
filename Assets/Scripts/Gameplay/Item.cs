using UnityEngine;

public enum ItemType
{
    Coin,
    Boost
}

public class Item : MonoBehaviour
{
    [Header("Item Settings")]
    [SerializeField] private ItemType itemType = ItemType.Coin;
    [SerializeField] private int coinValue = 50; // Giá trị coin
    [SerializeField] private float boostDuration = 5f; // Thời gian boost (nếu là boost item)
    [SerializeField] private float boostSpeedMultiplier = 2f; // Tốc độ boost
    
    [Header("Rotation Settings")]
    [SerializeField] private bool enableRotation = true; // Bật/tắt rotation
    [SerializeField] private Vector3 rotationSpeed = new Vector3(0, 100, 0); // Tốc độ xoay (độ/giây)

    void Update()
    {
        if (enableRotation)
        {
            // Xoay object theo rotationSpeed
            transform.Rotate(rotationSpeed * Time.deltaTime);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            CollectItem();
        }
    }

    void CollectItem()
    {
        switch (itemType)
        {
            case ItemType.Coin:
                CollectCoin();
                break;
            case ItemType.Boost:
                CollectBoost();
                break;
        }

        // Phá hủy item sau khi nhặt
        Destroy(gameObject);
    }

    void CollectCoin()
    {
        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.CollectCoin();
        }
    }

    void CollectBoost()
    {
        // Cập nhật ScoreManager trước
        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.CollectBoost();
        }
        
        // Kích hoạt boost cho player
        Player player = FindFirstObjectByType<Player>();
        if (player != null)
        {
            player.ActivateBoost(boostDuration);
            Debug.Log($"Boost activated! Duration: {boostDuration}s, Speed Multiplier: {boostSpeedMultiplier}x");
        }
    }

    // Public methods để có thể gọi từ bên ngoài
    public ItemType GetItemType() => itemType;
    public int GetCoinValue() => coinValue;
    public float GetBoostDuration() => boostDuration;
    public float GetBoostSpeedMultiplier() => boostSpeedMultiplier;
}
