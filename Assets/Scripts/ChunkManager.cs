using System.Collections.Generic;
using UnityEngine;

public class ChunkManager : MonoBehaviour
{
    [Header("Chunk References (Auto-Filled)")]
    public Transform endPoint;
    public List<EnemySpawnPoint> enemySpawnPoints = new List<EnemySpawnPoint>();

    // 💡 จุดต่อยอดสำหรับระบบ Inventory ในขั้นถัดไป (เช่น จุดเกิดหีบสมบัติ/ไอเทม)
    // public List<ItemSpawnPoint> itemSpawnPoints = new List<ItemSpawnPoint>();

    // ทำงานอัตโนมัติในหน้า Editor ตอนลากสคริปต์ใส่หรือแก้ไข Prefab (ประหยัดแรงและลดภาระ CPU ตอนรันเกม)
    private void OnValidate()
    {
        if (endPoint == null)
        {
            endPoint = transform.Find("EndPoint");
        }
    }

    // สร้างปุ่มกดดึงจุดเกิดทั้งหมดแบบอัตโนมัติ (คลิกขวาที่ชื่อสคริปต์ หรือกดจุด 3 จุดมุมขวาบนของ Component)
    [ContextMenu("Auto-Find All Spawn Points")]
    public void AutoFindSpawnPoints()
    {
        enemySpawnPoints = new List<EnemySpawnPoint>(GetComponentsInChildren<EnemySpawnPoint>(true));
        Debug.Log($"[{gameObject.name}] ดึงจุดเกิดศัตรูทั้งหมด {enemySpawnPoints.Count} จุดเรียบร้อย!");
    }

    // MapGenerator จะเรียกฟังก์ชันนี้ทันทีที่เสก Chunk นี้ลงฉาก
    public void InitializeChunk()
    {
        // เผื่อกรณีลืมกดเซฟ Prefab ให้เช็คสำรองอีกที
        if (endPoint == null) endPoint = transform.Find("EndPoint");
        if (enemySpawnPoints.Count == 0)
        {
            enemySpawnPoints.AddRange(GetComponentsInChildren<EnemySpawnPoint>());
        }

        // TODO: ในอนาคตสั่งเสกไอเทม/หีบสมบัติใน Chunk นี้ตรงนี้ได้เลย
    }
}