using UnityEngine;

public class ObjectSpawner : MonoBehaviour
{
    public GameObject[] coinPrefabs; // List coin prefabs
    public GameObject[] obstaclePrefabs; // List obstacle prefabs
    public GameObject[] boostPrefabs; // List boost prefabs

    float[] lanes = new float[] { -3f, 0f, 3f };
    
    [Header("Spawn Settings")]
    [SerializeField] private float spawnDistanceFromStart = 15f;
    [SerializeField] private float obstacleSpawnChance = 0.3f;
    [SerializeField] private float boostSpawnChance = 0.1f; // Tỉ lệ spawn boost thấp hơn

    private bool[] occupiedLanes = new bool[3]; // Track làn nào đã có obstacle

    public void SpawnObjects()
    {
        // Reset occupied lanes
        for (int i = 0; i < occupiedLanes.Length; i++)
        {
            occupiedLanes[i] = false;
        }
        
        SpawnObstacle();
        SpawnBoost(); // Spawn boost riêng biệt
        SpawnRandomCoinPattern();
    }

    void SpawnObstacle()
    {
        if (obstaclePrefabs == null || obstaclePrefabs.Length == 0) return;
        
        if (Random.value < obstacleSpawnChance)
        {
            // Chọn 2 làn khác nhau
            int firstLane = Random.Range(0, lanes.Length);
            int secondLane;
            
            // Đảm bảo làn thứ 2 khác làn thứ 1
            do
            {
                secondLane = Random.Range(0, lanes.Length);
            } while (secondLane == firstLane && lanes.Length > 1);
            
            // Spawn obstacle 1 (random từ list)
            GameObject obstaclePrefab1 = obstaclePrefabs[Random.Range(0, obstaclePrefabs.Length)];
            Vector3 localPos1 = new Vector3(lanes[firstLane], 0.5f, spawnDistanceFromStart);
            GameObject obstacle1 = Instantiate(obstaclePrefab1, transform);
            obstacle1.transform.localPosition = localPos1;
            occupiedLanes[firstLane] = true; // Đánh dấu làn đã có obstacle
            
            // Spawn obstacle 2 (random từ list)
            GameObject obstaclePrefab2 = obstaclePrefabs[Random.Range(0, obstaclePrefabs.Length)];
            Vector3 localPos2 = new Vector3(lanes[secondLane], 0.5f, spawnDistanceFromStart);
            GameObject obstacle2 = Instantiate(obstaclePrefab2, transform);
            obstacle2.transform.localPosition = localPos2;
            occupiedLanes[secondLane] = true; // Đánh dấu làn đã có obstacle
        }
    }

    void SpawnBoost()
    {
        if (boostPrefabs == null || boostPrefabs.Length == 0) return;
        
        if (Random.value < boostSpawnChance)
        {
            // Tìm làn trống (không có obstacle)
            int lane = -1;
            int attempts = 0;
            
            while (attempts < 10) // Thử tối đa 10 lần
            {
                int testLane = Random.Range(0, lanes.Length);
                if (!occupiedLanes[testLane])
                {
                    lane = testLane;
                    break;
                }
                attempts++;
            }
            
            // Nếu tìm được làn trống thì spawn
            if (lane >= 0)
            {
                // Random boost từ list
                GameObject boostPrefab = boostPrefabs[Random.Range(0, boostPrefabs.Length)];
                // Spawn ở vị trí Z khác một chút để tránh trùng với coin pattern
                Vector3 localPos = new Vector3(lanes[lane], 1f, spawnDistanceFromStart + 5f);
                GameObject boost = Instantiate(boostPrefab, transform);
                boost.transform.localPosition = localPos;
            }
        }
    }

    void SpawnRandomCoinPattern()
    {
        int pattern = Random.Range(0, 3);

        switch (pattern)
        {
            case 0: SpawnPattern_Line(); break;
            case 1: SpawnPattern_ZigZag(); break;
        }
    }

    void SpawnPattern_Line()
    {
        if (coinPrefabs == null || coinPrefabs.Length == 0) return;
        
        // Tìm làn trống
        int laneIndex = -1;
        for (int i = 0; i < lanes.Length; i++)
        {
            if (!occupiedLanes[i])
            {
                laneIndex = i;
                break;
            }
        }
        
        // Nếu không có làn trống, chọn random
        if (laneIndex < 0)
        {
            laneIndex = Random.Range(0, lanes.Length);
        }
        
        float laneX = lanes[laneIndex];

        for (int i = 0; i < 5; i++)
        {
            // Random coin từ list
            GameObject coinPrefab = coinPrefabs[Random.Range(0, coinPrefabs.Length)];
            Vector3 localPos = new Vector3(laneX, 1, spawnDistanceFromStart + i * 2f);
            GameObject coin = Instantiate(coinPrefab, transform);
            coin.transform.localPosition = localPos;
        }
    }

    void SpawnPattern_ZigZag()
    {
        if (coinPrefabs == null || coinPrefabs.Length == 0) return;
        
        // Tìm làn trống cho điểm bắt đầu
        int laneIndex = -1;
        for (int i = 0; i < lanes.Length; i++)
        {
            if (!occupiedLanes[i])
            {
                laneIndex = i;
                break;
            }
        }
        
        // Nếu không có làn trống, chọn random
        if (laneIndex < 0)
        {
            laneIndex = Random.Range(0, lanes.Length);
        }
        
        float laneX = lanes[laneIndex];

        int nextLaneIndex = Mathf.Clamp(laneIndex + (Random.value > 0.5f ? 1 : -1), 0, lanes.Length - 1);
        float zigX = lanes[nextLaneIndex];

        for (int i = 0; i < 5; i++)
        {
            float x = laneX;
            if (i == 2) x = zigX;

            // Random coin từ list
            GameObject coinPrefab = coinPrefabs[Random.Range(0, coinPrefabs.Length)];
            Vector3 localPos = new Vector3(x, 1, spawnDistanceFromStart + i * 2f);
            GameObject coin = Instantiate(coinPrefab, transform);
            coin.transform.localPosition = localPos;
        }
    }
}
