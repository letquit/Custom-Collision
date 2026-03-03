using System;
using System.Collections.Generic;
using System.Linq;
using ConcurrentCollections;
using Unity.Collections;
using UnityEngine;

/// <summary>
/// 管理与球体接触的地形三角形的组件，用于动态移除被接触的三角形
/// </summary>
public class ContactedTriangles : MonoBehaviour
{
    /// <summary>
    /// 地形预制体对象
    /// </summary>
    public GameObject terrainPrefab;

    /// <summary>
    /// 球体预制体对象
    /// </summary>
    public GameObject ballPrefab;

    /// <summary>
    /// 地形网格引用
    /// </summary>
    private Mesh mesh;

    /// <summary>
    /// 网格碰撞器引用
    /// </summary>
    private MeshCollider meshCollider;

    /// <summary>
    /// 碰撞器实例ID
    /// </summary>
    private int colliderId;

    /// <summary>
    /// 存储被接触的三角形索引的并发哈希集合
    /// </summary>
    private readonly ConcurrentHashSet<uint> touchedTriangles = new();

    /// <summary>
    /// 初始化游戏对象、设置地形和球体，并订阅物理接触修改事件
    /// </summary>
    private void Awake()
    {
        var terrain = Instantiate(terrainPrefab);
        terrain.transform.position = Vector3.zero;

        var meshFilter = terrain.GetComponent<MeshFilter>();
        if (meshFilter == null)
            meshFilter = terrain.AddComponent<MeshFilter>();
        mesh = meshFilter.mesh;

        var meshC = terrain.GetComponent<MeshCollider>();
        if (meshC == null)
            meshC = terrain.AddComponent<MeshCollider>();
        meshCollider = meshC;
        colliderId = meshCollider.GetInstanceID();

        var ball = Instantiate(ballPrefab);
        ball.transform.position = new Vector3(2, 5, 2);
        ball.GetComponent<SphereCollider>().hasModifiableContacts = true;

        Physics.ContactModifyEvent += StoreTouchedTriangles;
    }

    /// <summary>
    /// 清理物理接触修改事件订阅
    /// </summary>
    private void OnDestroy()
    {
        Physics.ContactModifyEvent -= StoreTouchedTriangles;
    }

    /// <summary>
    /// 处理物理接触修改事件，存储被接触的三角形索引并忽略这些接触
    /// </summary>
    /// <param name="scene">物理场景</param>
    /// <param name="pairs">可修改的接触对数组</param>
    private void StoreTouchedTriangles(PhysicsScene scene, NativeArray<ModifiableContactPair> pairs)
    {
        foreach (var pair in pairs)
        {
            if (pair.colliderInstanceID != colliderId && pair.otherColliderInstanceID != colliderId)
                continue;

            for (int i = 0; i < pair.contactCount; i++)
            {
                uint faceIndex = pair.GetFaceIndex(i);
                touchedTriangles.Add(faceIndex);
                pair.IgnoreContact(i);
            }
        }
    }

    /// <summary>
    /// 在固定更新中处理被接触的三角形，从网格中移除这些三角形
    /// </summary>
    private void FixedUpdate()
    {
        if (touchedTriangles.IsEmpty) return;

        var triangleIndices = new List<uint>(touchedTriangles.ToList());
        touchedTriangles.Clear();

        List<int> updatedTriangles = new List<int>();
        int[] originalTriangles = mesh.triangles;

        // 遍历原始三角形，过滤掉被接触的三角形
        for (int i = 0; i < originalTriangles.Length; i += 3)
        {
            int triangleIndex = i / 3;

            if (triangleIndices.Contains((uint)triangleIndex))
            {
                continue;
            }

            updatedTriangles.Add(originalTriangles[i + 0]);
            updatedTriangles.Add(originalTriangles[i + 1]);
            updatedTriangles.Add(originalTriangles[i + 2]);
        }

        // 更新网格的三角形数据并重新计算法线和边界
        mesh.triangles = updatedTriangles.ToArray();
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        // 强制更新碰撞器的内部网格数据
        meshCollider.sharedMesh = null; // Force internal collider update
        meshCollider.sharedMesh = mesh;
    }
}