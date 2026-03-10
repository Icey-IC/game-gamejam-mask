using UnityEngine;
using UnityEngine.AI;

public class NPCSpawner : MonoBehaviour
{
    [Header("生成设置")]
    public GameObject[] normalNPCPrefabs;
    public GameObject[] specialNPCPrefabs;
    public int baseNPCCount = 100; // 基础NPC数量

    [Header("生成权重（可选）")]
    [Tooltip("如果不设置，则随机均匀分配。设置后按权重生成")]
    public float[] spawnWeights;

    [Header("平行四边形范围")]
    public Vector2 corner1 = new Vector2(0, 0);
    public Vector2 corner2 = new Vector2(10, 5);
    public Vector2 corner3 = new Vector2(15, 5);
    public Vector2 corner4 = new Vector2(5, 0);

    void Start()
    {
        SpawnNPCs();
    }

    void SpawnNPCs()
    {
        if (normalNPCPrefabs.Length == 0)
        {
            Debug.LogError("没有设置普通NPC Prefab！");
            return;
        }

        if (specialNPCPrefabs.Length == 0)
        {
            Debug.LogError("没有设置特殊NPC Prefab！");
            return;
        }

        // 计算实际NPC数量 = 基础数量 + 难度加成
        int totalNPCCount = baseNPCCount + GameManager.npcCountBonus;
        Debug.Log($"生成NPC数量: {totalNPCCount} (基础: {baseNPCCount}, 加成: {GameManager.npcCountBonus})");

        // 随机选择一种特殊NPC
        GameObject selectedSpecialNPC = specialNPCPrefabs[Random.Range(0, specialNPCPrefabs.Length)];
        Debug.Log($"本轮选中的特殊NPC: {selectedSpecialNPC.name}");

        for (int i = 0; i < totalNPCCount; i++)
        {
            Vector3 spawnPos = GetRandomPointInParallelogram();
            GameObject prefab;

            if (i == 0)
            {
                prefab = selectedSpecialNPC;
            }
            else
            {
                prefab = GetRandomNormalNPCPrefab();
            }

            GameObject npc = Instantiate(prefab, spawnPos, Quaternion.identity);
            npc.transform.parent = transform;
            npc.name = (i == 0) ? "SpecialNPC" : $"NPC_{i}";
        }
    }

    GameObject GetRandomNormalNPCPrefab()
    {
        if (spawnWeights == null || spawnWeights.Length != normalNPCPrefabs.Length)
        {
            return normalNPCPrefabs[Random.Range(0, normalNPCPrefabs.Length)];
        }

        float totalWeight = 0f;
        foreach (float weight in spawnWeights)
        {
            totalWeight += weight;
        }

        float randomValue = Random.Range(0f, totalWeight);
        float currentWeight = 0f;

        for (int i = 0; i < normalNPCPrefabs.Length; i++)
        {
            currentWeight += spawnWeights[i];
            if (randomValue <= currentWeight)
            {
                return normalNPCPrefabs[i];
            }
        }

        return normalNPCPrefabs[0];
    }

    Vector3 GetRandomPointInParallelogram()
    {
        float u = Random.value;
        float v = Random.value;

        Vector2 point = corner1 + u * (corner2 - corner1) + v * (corner4 - corner1);

        return new Vector3(point.x, point.y, 0);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(corner1, corner2);
        Gizmos.DrawLine(corner2, corner3);
        Gizmos.DrawLine(corner3, corner4);
        Gizmos.DrawLine(corner4, corner1);
    }
}