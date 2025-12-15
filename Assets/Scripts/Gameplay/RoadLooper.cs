using UnityEngine;

public class RoadLooper : MonoBehaviour
{
    [Header("Road Settings")]
    public Transform player;
    public GameObject roadPrefab;
    public float roadLength = 50f;
    public int initialRoadCount = 3;

    [Header("Speed Settings")]
    public float moveSpeed = 10f;
    public float speedIncreaseAmount = 2f;
    public float speedIncreaseInterval = 10f;

    [Header("Spawner Settings")]
    public GameObject[] coinPrefabs; // List coin prefabs
    public GameObject[] obstaclePrefabs; // List obstacle prefabs
    public GameObject[] boostPrefabs; // List boost prefabs
    
    [Header("Finish Settings")]
    public GameObject finishLinePrefab; // Prefab vạch đích
    public float finishTime = 120f; // Thời gian để kết thúc

    private float speedTimer = 0f;
    private float gameTimer = 0f;
    private GameObject[] roads;
    private float baseSpeed;
    private bool finishSpawned = false;
    private bool gameFinished = false;
    private bool isPaused = false; // Dừng game khi player chết
    private GameObject finishLineObject; // Lưu reference finish line

    void Start()
    {
        baseSpeed = moveSpeed; // Lưu tốc độ ban đầu
        roads = new GameObject[initialRoadCount];

        for (int i = 0; i < initialRoadCount; i++)
        {
            Vector3 spawnPos = new Vector3(0, 0, i * roadLength);
            roads[i] = Instantiate(roadPrefab, spawnPos, Quaternion.identity);
            
            // Spawn objects ngay từ đầu (trừ đường đầu tiên để player an toàn)
            if (i > 0)
            {
                SpawnObjects(roads[i]);
            }
        }
    }

    void Update()
    {
        if (isPaused) return; // Dừng nếu game bị pause
        
        float delta = moveSpeed * Time.deltaTime;
        speedTimer += Time.deltaTime;
        gameTimer += Time.deltaTime;

        // Tăng tốc độ theo thời gian (nếu chưa finish)
        if (speedTimer >= speedIncreaseInterval && !gameFinished)
        {
            moveSpeed += speedIncreaseAmount;
            speedTimer = 0f;
            
            // Cập nhật score multiplier
            if (ScoreManager.Instance != null)
            {
                ScoreManager.Instance.UpdateScoreMultiplier(moveSpeed, baseSpeed);
            }
        }
        
        // Kiểm tra spawn finish line
        if (gameTimer >= finishTime - 10f && !finishSpawned)
        {
            SpawnFinishLine();
            finishSpawned = true;
        }

        // Di chuyển tất cả đường về phía player (chỉ dừng khi gameFinished)
        if (!gameFinished)
        {
            // Di chuyển finish line nếu đã spawn
            if (finishSpawned && finishLineObject != null)
            {
                finishLineObject.transform.position -= new Vector3(0, 0, delta);
            }
            
            foreach (var road in roads)
            {
                road.transform.position -= new Vector3(0, 0, delta);

                // Khi đường đi qua player → đặt lại phía trước
                if (road.transform.position.z < player.position.z - roadLength)
                {
                    // Xóa objects cũ
                    ClearObjects(road);

                    // Tìm đường xa nhất và đặt road này phía trước
                    GameObject farthest = GetFarthestRoad();
                    road.transform.position = farthest.transform.position + new Vector3(0, 0, roadLength);

                    // Spawn objects mới (chỉ khi chưa spawn finish line)
                    if (!finishSpawned)
                    {
                        SpawnObjects(road);
                    }
                }
            }
        }
    }

    GameObject GetFarthestRoad()
    {
        GameObject farthest = roads[0];
        foreach (var r in roads)
        {
            if (r.transform.position.z > farthest.transform.position.z)
                farthest = r;
        }
        return farthest;
    }

    void SpawnObjects(GameObject road)
    {
        ObjectSpawner spawner = road.GetComponent<ObjectSpawner>();
        if (spawner == null)
        {
            spawner = road.AddComponent<ObjectSpawner>();
        }

        spawner.coinPrefabs = coinPrefabs;
        spawner.obstaclePrefabs = obstaclePrefabs;
        spawner.boostPrefabs = boostPrefabs;
        spawner.SpawnObjects();
    }

    void ClearObjects(GameObject road)
    {
        foreach (Transform child in road.transform)
        {
            if (child.CompareTag("Coin") || child.CompareTag("Obstacle") || child.CompareTag("Boost"))
            {
                Destroy(child.gameObject);
            }
        }
    }
    
    void SpawnFinishLine()
    {
        if (finishLinePrefab == null)
        {
            Debug.LogWarning("Finish Line Prefab is not assigned!");
            return;
        }
        
        // Tìm đường xa nhất
        GameObject farthest = GetFarthestRoad();
        
        // Spawn finish line phía trước đường xa nhất
        Vector3 finishPos = farthest.transform.position + new Vector3(0, -1.33f, roadLength * 1.5f);
        finishLineObject = Instantiate(finishLinePrefab, finishPos, finishLinePrefab.transform.rotation);
        
        // Thêm trigger để detect player
        FinishLine finishScript = finishLineObject.GetComponent<FinishLine>();
        if (finishScript != null)
        {
            finishScript.onFinishReached = FinishGame;
        }
        
        Debug.Log("Finish line spawned!");
    }
    
    public void FinishGame()
    {
        gameFinished = true;
        
        Debug.Log("=============================");
        Debug.Log("        YOU WIN!           ");
        Debug.Log($"Final Score: {ScoreManager.Instance?.GetScore()}");
        Debug.Log($"Total Coins: {ScoreManager.Instance?.GetTotalCoins()}");
        Debug.Log($"Time: {gameTimer:F1}s");
        Debug.Log("=============================");
        
        // Có thể trigger events ở đây
        // Ví dụ: hiển thị màn hình kết quả, lưu high score...
    }
    
    public void PauseGame()
    {
        isPaused = true;
        Debug.Log("RoadLooper paused!");
    }
    
    public void ResumeGame()
    {
        isPaused = false;
        Debug.Log("RoadLooper resumed!");
    }
    
    public float GetGameTimer() => gameTimer;
    public bool IsGameFinished() => gameFinished;
}
