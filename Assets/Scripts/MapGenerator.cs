using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class WeightedChunk
{
    public ChunkManager chunkPrefab;
    [Tooltip("น้ำหนักโอกาสออกตั้งต้น (เลขยิ่งเยอะ ยิ่งออกบ่อย)")]
    [Range(1f, 100f)] public float baseWeight = 50f;

    [HideInInspector] public float currentWeight;
    [HideInInspector] public int spawnCount;

    public void ResetStats()
    {
        currentWeight = baseWeight;
        spawnCount = 0;
    }
}

public class MapGenerator : MonoBehaviour
{
    [Header("Stage Structure (โครงสร้างด่าน)")]
    public ChunkManager startChunk;          // จุดเริ่มต้น (Safe Zone)
    public int chunksBeforeCheckpoint = 3;   // จำนวน Chunk สุ่มก่อนถึงจุดเซฟ
    public ChunkManager checkpointChunk;     // จุดเซฟกลางด่าน (เสาธง)
    public int chunksAfterCheckpoint = 3;    // จำนวน Chunk สุ่มหลังผ่านจุดเซฟ
    public ChunkManager endgameChunk;        // จุดจบด่าน (ปราสาท)

    [Header("Random Pool & Rate Decay")]
    public List<WeightedChunk> normalChunkPool = new List<WeightedChunk>();
    [Tooltip("ตัวคูณลดเรทเมื่อ Chunk นั้นออกไปแล้ว (0.5 = โอกาสออกลดลงครึ่งหนึ่งทุกครั้งที่ออก)")]
    [Range(0.1f, 0.9f)] public float weightDecayFactor = 0.5f;

    [Header("Spawn Position")]
    public Transform startPosition;

    [Header("Enemy Pool Settings")]
    public GameObject[] groundEnemies;
    public GameObject[] flyingEnemies;

    private List<EnemySpawnPoint> allSpawnPoints = new List<EnemySpawnPoint>();

    private void Start()
    {
        GenerateMap();
    }

    private void Update()
    {
        HandleEnemyRespawns();
    }

    public void GenerateMap()
    {
        allSpawnPoints.Clear();
        
        // รีเซ็ตเรทการสุ่มและจำนวนครั้งที่ออกของทุก Chunk ก่อนสร้างด่าน
        foreach (var entry in normalChunkPool)
        {
            entry.ResetStats();
        }

        Vector3 nextSpawnPos = startPosition.position;

        // 1. วาง Start Chunk (ถ้าใส่ไว้)
        if (startChunk != null)
        {
            nextSpawnPos = PlaceChunk(startChunk, nextSpawnPos);
        }

        // 2. สุ่มวาง Chunk ช่วงแรก
        for (int i = 0; i < chunksBeforeCheckpoint; i++)
        {
            ChunkManager chosen = GetWeightedRandomChunk();
            if (chosen != null) nextSpawnPos = PlaceChunk(chosen, nextSpawnPos);
        }

        // 3. วาง Checkpoint Chunk (ถ้าใส่ไว้)
        if (checkpointChunk != null)
        {
            nextSpawnPos = PlaceChunk(checkpointChunk, nextSpawnPos);
        }

        // 4. สุ่มวาง Chunk ช่วงหลัง
        for (int i = 0; i < chunksAfterCheckpoint; i++)
        {
            ChunkManager chosen = GetWeightedRandomChunk();
            if (chosen != null) nextSpawnPos = PlaceChunk(chosen, nextSpawnPos);
        }

        // 5. วาง Endgame Chunk ปิดท้ายด่าน (ถ้าใส่ไว้)
        if (endgameChunk != null)
        {
            PlaceChunk(endgameChunk, nextSpawnPos);
        }
    }

    private Vector3 PlaceChunk(ChunkManager prefab, Vector3 spawnPos)
    {
        ChunkManager newChunk = Instantiate(prefab, spawnPos, Quaternion.identity, transform);
        newChunk.InitializeChunk();

        // ดึงจุดเกิดศัตรูจาก ChunkManager มาเก็บไว้ในศูนย์กลาง
        if (newChunk.enemySpawnPoints != null && newChunk.enemySpawnPoints.Count > 0)
        {
            allSpawnPoints.AddRange(newChunk.enemySpawnPoints);
        }

        if (newChunk.endPoint != null)
        {
            return newChunk.endPoint.position;
        }
        else
        {
            Debug.LogError($"Chunk {newChunk.name} ไม่มี EndPoint! ด่านถัดไปจะต่อไม่ติด");
            return spawnPos;
        }
    }

    // อัลกอริทึมสุ่มแบบถ่วงน้ำหนักและปรับลดเรทอัตโนมัติ (Dynamic Weighted Random)
    private ChunkManager GetWeightedRandomChunk()
    {
        float totalWeight = 0f;
        foreach (var entry in normalChunkPool)
        {
            if (entry.chunkPrefab != null) totalWeight += entry.currentWeight;
        }

        if (totalWeight <= 0f) return null;

        float randomRoll = Random.Range(0f, totalWeight);
        float cumulativeWeight = 0f;

        foreach (var entry in normalChunkPool)
        {
            if (entry.chunkPrefab == null) continue;

            cumulativeWeight += entry.currentWeight;
            if (randomRoll <= cumulativeWeight)
            {
                // อัปเดตสถิติและลดน้ำหนักของ Chunk นี้ลง เพื่อเปิดโอกาสให้ Chunk อื่นออกบ้าง
                entry.spawnCount++;
                entry.currentWeight = Mathf.Max(1f, entry.baseWeight * Mathf.Pow(weightDecayFactor, entry.spawnCount));
                return entry.chunkPrefab;
            }
        }

        return normalChunkPool[0].chunkPrefab;
    }

    private void HandleEnemyRespawns()
    {
        foreach (EnemySpawnPoint node in allSpawnPoints)
        {
            if (node == null || node.currentSpawnCount >= node.maxSpawns) continue;

            if (node.activeEnemy == null)
            {
                node.respawnTimer += Time.deltaTime;
                if (node.respawnTimer >= node.respawnDelay)
                {
                    SpawnEnemiesAtNode(node);
                    node.respawnTimer = 0f;
                }
            }
        }
    }

    public void SpawnEnemiesAtNode(EnemySpawnPoint node)
    {
        GameObject[] targetPool = (node.nodeType == SpawnNodeType.Ground) ? groundEnemies : flyingEnemies;
        if (targetPool.Length == 0) return;

        int randomIndex = Random.Range(0, targetPool.Length);
        GameObject spawned = Instantiate(targetPool[randomIndex], node.transform.position, Quaternion.identity);

        node.activeEnemy = spawned;
        node.currentSpawnCount++;
    }
}