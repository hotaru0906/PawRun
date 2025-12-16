using UnityEngine;
using UnityEngine.Events;
using System.Collections;

public class Player : MonoBehaviour
{
    [Header("Lane Settings")]
    [SerializeField] private float laneDistance = 3f; // Khoảng cách giữa các làn
    [SerializeField] private float laneChangeSpeed = 10f; // Tốc độ chuyển làn
    
    [Header("Jump Settings")]
    [SerializeField] private float jumpForce = 10f;
    [SerializeField] private float gravity = -20f;
    
    [Header("Ground Check")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundDistance = 0.2f;
    [SerializeField] private LayerMask groundMask;
    
    [Header("Health Settings")]
    [SerializeField] private int maxHealth = 2;
    [SerializeField] private float healthRegenTime = 10f; // Thời gian hồi 1 mạng
    [SerializeField] private float invincibilityTime = 1f; // Thời gian bất tử sau khi bị hit
    
    [Header("Sound Settings")]
    [SerializeField] private string jumpSoundName = "Jump";
    [SerializeField] private string crashSoundName = "Crash";
    [SerializeField] private string boostSoundName = "Boost";
    
    [Header("Skin Settings")]
    [SerializeField] private GameObject[] skinModels; // Mảng chứa các model chó trong Player
    
    [Header("Game Over Settings")]
    [SerializeField] private UIVFX gameOverVFX; // Reference đến GameOver VFX
    [SerializeField] private float gameOverDelay = 2f; // Thời gian delay trước khi hiện GameOver UI
    
    // Health system
    private int currentHealth;
    private float healthRegenTimer = 0f;
    private bool isInvincible = false;
    private float invincibilityTimer = 0f;
    private bool isDead = false;
    
    // Boost system
    private bool hasBoost = false;
    private float boostTimer = 0f;
    
    // Events
    public UnityEvent<int, int> OnHealthChanged; // (currentHealth, maxHealth)
    public UnityEvent OnGameOver;
    
    // Lane system
    private int currentLane = 1; // 0 = trái, 1 = giữa, 2 = phải
    private Vector3 targetPosition;
    
    // Jump system
    private CharacterController characterController;
    private Vector3 velocity;
    private bool isGrounded;
    
    // Input cooldown
    private float inputCooldown = 0f;
    private const float COOLDOWN_TIME = 0.2f;

    void Start()
    {
        characterController = GetComponent<CharacterController>();
        if (characterController == null)
        {
            Debug.LogError("CharacterController component is missing!");
        }
        
        // Khởi tạo vị trí mục tiêu
        targetPosition = transform.position;
        
        // Khởi tạo health
        currentHealth = maxHealth;
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
        ApplySkin();
    }

    void Update()
    {
        if (isDead) return; // Không xử lý gì nếu đã chết
        
        CheckGround();
        HandleInput();
        MoveLane();
        ApplyGravityAndJump();
        HandleHealthRegen();
        HandleInvincibility();
        HandleBoost();
    }

    void CheckGround()
    {
        if (groundCheck != null)
        {
            isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);
        }
        else
        {
            // Fallback nếu không có groundCheck
            isGrounded = characterController.isGrounded;
        }
        
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f; // Giữ player sát mặt đất
        }
    }

    void HandleInput()
    {
        // Giảm cooldown
        if (inputCooldown > 0)
        {
            inputCooldown -= Time.deltaTime;
        }

        // Xử lý input chuyển làn
        if (inputCooldown <= 0)
        {
            if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
            {
                ChangeLane(-1); // Sang trái
                inputCooldown = COOLDOWN_TIME;
            }
            else if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
            {
                ChangeLane(1); // Sang phải
                inputCooldown = COOLDOWN_TIME;
            }
        }

        // Xử lý nhảy
        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.Space))
        {
            if (isGrounded)
            {
                Jump();
            }
        }
    }

    void ChangeLane(int direction)
    {
        // Cập nhật làn hiện tại
        currentLane = Mathf.Clamp(currentLane + direction, 0, 2);
        
        // Tính toán vị trí X mục tiêu dựa trên làn
        float targetX = (currentLane - 1) * laneDistance; // -1, 0, 1 nhân với khoảng cách
        targetPosition = new Vector3(targetX, transform.position.y, transform.position.z);
    }

    void MoveLane()
    {
        // Di chuyển mượt mà đến vị trí làn mục tiêu
        if (Mathf.Abs(transform.position.x - targetPosition.x) > 0.01f)
        {
            Vector3 newPosition = transform.position;
            newPosition.x = Mathf.Lerp(transform.position.x, targetPosition.x, laneChangeSpeed * Time.deltaTime);
            
            // Tính toán movement cho CharacterController
            Vector3 movement = newPosition - transform.position;
            characterController.Move(movement);
        }
    }

    void Jump()
    {
        velocity.y = Mathf.Sqrt(jumpForce * -2f * gravity);
        
        // Play jump sound
        if (SoundController.Instance != null)
        {
            SoundController.Instance.PlaySFX(jumpSoundName);
        }
    }

    void ApplyGravityAndJump()
    {
        // Áp dụng trọng lực
        velocity.y += gravity * Time.deltaTime;
        
        // Di chuyển theo trục Y (nhảy và rơi)
        characterController.Move(velocity * Time.deltaTime);
    }

    // ==================== HEALTH SYSTEM ====================
    
    void HandleHealthRegen()
    {
        // Chỉ hồi máu nếu chưa full máu
        if (currentHealth < maxHealth)
        {
            healthRegenTimer += Time.deltaTime;
            
            if (healthRegenTimer >= healthRegenTime)
            {
                RegenerateHealth();
                healthRegenTimer = 0f;
            }
        }
        else
        {
            healthRegenTimer = 0f; // Reset timer khi full máu
        }
    }
    
    void HandleInvincibility()
    {
        if (isInvincible)
        {
            invincibilityTimer -= Time.deltaTime;
            
            if (invincibilityTimer <= 0f)
            {
                isInvincible = false;
            }
        }
    }
    
    void HandleBoost()
    {
        if (hasBoost)
        {
            boostTimer -= Time.deltaTime;
            
            if (boostTimer <= 0f)
            {
                hasBoost = false;
                Debug.Log("Boost ended!");
            }
        }
    }
    
    public void TakeDamage(int damage = 1)
    {
        // Không nhận sát thương nếu đang có boost
        if (isDead || isInvincible || hasBoost) return;
        
        currentHealth -= damage;
        currentHealth = Mathf.Max(0, currentHealth);
        
        Debug.Log($"Player took damage! Health: {currentHealth}/{maxHealth}");
        
        // Trigger event
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
        
        // Reset health regen timer khi bị damage
        healthRegenTimer = 0f;
        
        // Kích hoạt bất tử tạm thời
        isInvincible = true;
        invincibilityTimer = invincibilityTime;
        
        if (currentHealth <= 0)
        {
            Die();
        }
    }
    
    void RegenerateHealth()
    {
        if (currentHealth < maxHealth)
        {
            currentHealth++;
            Debug.Log($"Health regenerated! Health: {currentHealth}/{maxHealth}");
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
        }
    }
    
    public void ActivateBoost(float duration)
    {
        hasBoost = true;
        boostTimer = duration;
        Debug.Log($"Boost activated for {duration} seconds!");
        
        // Play boost sound
        if (SoundController.Instance != null)
        {
            SoundController.Instance.PlaySFX(boostSoundName);
        }
    }
    
    void Die()
    {
        isDead = true;
        Debug.Log("Game Over!");
        
        // Trigger game over event
        OnGameOver?.Invoke();
        
        // Dừng RoadLooper
        RoadLooper roadLooper = FindFirstObjectByType<RoadLooper>();
        if (roadLooper != null)
        {
            roadLooper.PauseGame();
        }
        
        // Dừng cộng điểm
        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.StopScoring();
        }
        
        // Enemy tiến đến player và không lùi lại
        EnemyController enemy = FindFirstObjectByType<EnemyController>();
        if (enemy != null)
        {
            enemy.StayAtPlayer();
        }
        
        // Play dog cry sound
        if (SoundController.Instance != null)
        {
            SoundController.Instance.PlaySFX("dogcry");
        }
        
        // Hiển thị GameOver UI sau delay
        StartCoroutine(ShowGameOverUI());
    }
    
    private IEnumerator ShowGameOverUI()
    {
        Debug.Log($"Player: Waiting {gameOverDelay} seconds before showing GameOver UI...");
        
        // Đợi enemy đi đến player
        yield return new WaitForSeconds(gameOverDelay);
        
        Debug.Log("Player: Showing GameOver UI now!");
        
        // Hiển thị GameOver UI
        if (gameOverVFX != null)
        {
            gameOverVFX.FadeInUI();
            Debug.Log("Player: GameOver VFX triggered!");
        }
        else
        {
            Debug.LogWarning("Player: gameOverVFX is not assigned!");
        }
    }
    
    void OnTriggerEnter(Collider other)
    {
        // Kiểm tra vật cản (trigger collider)
        if (other.CompareTag("Obstacle"))
        {
            // Play crash sound
            if (SoundController.Instance != null)
            {
                SoundController.Instance.PlaySFX(crashSoundName);
            }
            
            TakeDamage(1);
            Destroy(other.gameObject);
            return;
        }
        
        // Kiểm tra item (Coin hoặc Boost)
        Item item = other.GetComponent<Item>();
        if (item != null)
        {
            // Item script tự xử lý khi player chạm vào
            return;
        }
        
        // Fallback: Kiểm tra tag Coin nếu không có Item script
        if (other.CompareTag("Coin"))
        {
            if (ScoreManager.Instance != null)
            {
                ScoreManager.Instance.CollectCoin();
            }
            Destroy(other.gameObject);
        }
    }
    
    // ==================== PUBLIC METHODS ====================
    
    public int GetCurrentHealth() => currentHealth;
    public int GetMaxHealth() => maxHealth;
    public bool IsDead() => isDead;
    public bool IsInvincible() => isInvincible;
    public float GetHealthRegenProgress() => healthRegenTimer / healthRegenTime;
    public bool HasBoost() => hasBoost;
    public float GetBoostTimeRemaining() => boostTimer;

    // Visualize ground check trong Scene view
    void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundDistance);
        }
        
        // Hiển thị các làn đường
        Gizmos.color = Color.yellow;
        for (int i = 0; i < 3; i++)
        {
            float xPos = (i - 1) * laneDistance;
            Vector3 lanePos = new Vector3(xPos, transform.position.y, transform.position.z);
            Gizmos.DrawWireSphere(lanePos, 0.5f);
        }
    }
    
    // Apply skin dựa vào GameManager
    void ApplySkin()
    {
        if (skinModels == null || skinModels.Length == 0)
        {
            Debug.LogWarning("Skin models not assigned!");
            return;
        }
        
        int skinIndex = 0;
        
        // Lấy skin từ GameManager hoặc PlayerPrefs
        if (GameManager.Instance != null)
        {
            skinIndex = GameManager.Instance.GetCurrentSkinIndex();
        }
        else
        {
            skinIndex = PlayerPrefs.GetInt("CurrentSkin", 0);
        }
        
        // Tắt tất cả skin models
        for (int i = 0; i < skinModels.Length; i++)
        {
            if (skinModels[i] != null)
            {
                skinModels[i].SetActive(false);
            }
        }
        
        // Bật skin được chọn
        if (skinIndex >= 0 && skinIndex < skinModels.Length)
        {
            if (skinModels[skinIndex] != null)
            {
                skinModels[skinIndex].SetActive(true);
                Debug.Log($"Applied skin index: {skinIndex}");
            }
        }
    }
}
