using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform player;
    
    [Header("Lane Settings")]
    [SerializeField] private float laneDistance = 3f;
    [SerializeField] private float laneChangeSpeed = 8f;
    [SerializeField] private float followDelay = 0.1f;
    
    [Header("Z Movement Settings")]
    [SerializeField] private float closeDistance = -5f; // Khoảng cách gần player
    [SerializeField] private float farDistance = -10f; // Khoảng cách xa player
    [SerializeField] private float moveSpeed = 10f; // Tốc độ di chuyển Z
    [SerializeField] private float advanceTime = 5f; // Thời gian ở gần trước khi lùi
    
    [Header("Wheel Settings")]
    [SerializeField] private Transform frontWheel; // Bánh trước
    [SerializeField] private Transform backWheel; // Bánh sau
    [SerializeField] private float wheelRotationSpeed = 360f; // Tốc độ xoay bánh (độ/giây)
    
    private int currentLane = 1;
    private int targetLane = 1;
    private float delayTimer = 0f;
    private float advanceTimer = 0f;
    
    private float targetZOffset;
    private bool hasAdvanced = false; // Đã tiến lần đầu chưa
    private bool isPlayerDead = false; // Player đã chết chưa

    void Start()
    {
        // Tìm player
        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) player = playerObj.transform;
        }
        
        // Bắt đầu ở xa
        targetZOffset = farDistance;
        
        if (player != null)
        {
            Vector3 startPos = player.position;
            startPos.z += farDistance;
            startPos.x = 0;
            transform.position = startPos;
        }
        
        // Đăng ký event khi player bị damage
        Player playerScript = player?.GetComponent<Player>();
        if (playerScript != null)
        {
            playerScript.OnHealthChanged.AddListener(OnPlayerDamaged);
        }
    }

    void Update()
    {
        if (player == null) return;
        
        UpdateLaneTracking();
        MoveLane();
        MoveZ();
        RotateWheels();
    }
    
    private void OnPlayerDamaged(int health, int maxHealth)
    {
        // Chỉ advance nếu player chưa chết
        if (health > 0 && !isPlayerDead)
        {
            AdvanceToPlayer();
        }
    }

    void UpdateLaneTracking()
    {
        // Lấy làn của player
        float playerX = player.position.x;
        int playerLane = Mathf.RoundToInt((playerX / laneDistance) + 1);
        playerLane = Mathf.Clamp(playerLane, 0, 2);
        
        // Đổi làn với delay
        if (playerLane != targetLane)
        {
            delayTimer += Time.deltaTime;
            if (delayTimer >= followDelay)
            {
                targetLane = playerLane;
                currentLane = targetLane;
                delayTimer = 0f;
            }
        }
        else
        {
            delayTimer = 0f;
        }
    }

    void MoveLane()
    {
        // Di chuyển X (trái phải)
        float targetX = (currentLane - 1) * laneDistance;
        Vector3 newPos = transform.position;
        newPos.x = Mathf.Lerp(newPos.x, targetX, laneChangeSpeed * Time.deltaTime);
        transform.position = newPos;
    }

    void MoveZ()
    {
        // Kiểm tra player còn sống không
        Player playerScript = player?.GetComponent<Player>();
        isPlayerDead = playerScript != null && playerScript.IsDead();
        
        if (!isPlayerDead)
        {
            // Logic bình thường: tiến lần đầu -> đợi 5s -> lùi
            
            // Nếu chưa tiến lần đầu, tự động tiến
            if (!hasAdvanced && targetZOffset == farDistance)
            {
                targetZOffset = closeDistance;
                hasAdvanced = true;
                advanceTimer = 0f;
                Debug.Log("Enemy advancing initially...");
            }
            
            // Nếu đang ở gần, đếm thời gian để lùi
            if (targetZOffset == closeDistance)
            {
                advanceTimer += Time.deltaTime;
                
                if (advanceTimer >= advanceTime)
                {
                    // Sau 5s, lùi về
                    targetZOffset = farDistance;
                    advanceTimer = 0f;
                    Debug.Log("Enemy retreating...");
                }
            }
        }
        
        // Di chuyển Z về vị trí mục tiêu
        float targetZ = player.position.z + targetZOffset;
        Vector3 newPos = transform.position;
        newPos.z = Mathf.MoveTowards(newPos.z, targetZ, moveSpeed * Time.deltaTime);
        transform.position = newPos;
    }
    
    void RotateWheels()
    {
        // Xoay bánh xe quanh trục cục bộ của chính bánh xe
        float rotationAmount = wheelRotationSpeed * Time.deltaTime;
        
        if (frontWheel != null)
        {
            frontWheel.Rotate(Vector3.right * rotationAmount, Space.Self);
        }
        
        if (backWheel != null)
        {
            backWheel.Rotate(Vector3.right * rotationAmount, Space.Self);
        }
    }

    // ==================== PUBLIC METHODS ====================
    
    public void AdvanceToPlayer()
    {
        // Chỉ advance nếu player chưa chết
        if (!isPlayerDead)
        {
            targetZOffset = closeDistance;
            advanceTimer = 0f;
            Debug.Log("Enemy advancing to player!");
        }
    }
    
    public void StayAtPlayer()
    {
        // Khi player chết, dí sát và không lùi nữa
        isPlayerDead = true;
        targetZOffset = 0f; // Dí sát player
        moveSpeed = 15f; // Tăng tốc độ
        Debug.Log("Enemy staying at player (player dead)!");
    }
}
