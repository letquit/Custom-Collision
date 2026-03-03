using System;
using Unity.Collections;
using UnityEngine;

/// <summary>
/// 实现单向墙壁功能的组件，允许物体从指定方向穿过墙壁，但从相反方向被阻挡
/// </summary>
public class OneWayWall : MonoBehaviour
{
    /// <summary>
    /// 允许物体通过墙壁的方向（法线方向）
    /// 物体可以从 -passDirection 方向移动到 +passDirection 方向穿过墙壁
    /// </summary>
    public Vector3 passDirection = Vector3.forward; // Objects can pass *through* the wall from -z to +z

    /// <summary>
    /// 小球实例化时的位置
    /// </summary>
    public Vector3 spawnPosition = new(0, 1f, -5f);

    /// <summary>
    /// 用于测试单向墙壁功能的小球预制件
    /// </summary>
    public GameObject ballPrefab;

    /// <summary>
    /// 初始化组件，设置单向墙壁参数并创建测试小球
    /// </summary>
    private void Awake()
    {
        passDirection = passDirection.normalized;

        var ball = Instantiate(ballPrefab, transform);
        ball.transform.position = spawnPosition;

        var rigidBody = ball.GetComponent<Rigidbody>();
        if (rigidBody == null)
            rigidBody = ball.AddComponent<Rigidbody>();
        rigidBody.linearVelocity = Vector3.forward * 30f;

        var sphereCollider = ball.GetComponent<SphereCollider>();
        if (sphereCollider == null)
            sphereCollider = ball.AddComponent<SphereCollider>();
        sphereCollider.hasModifiableContacts = true;

        Physics.ContactModifyEvent += OneWayFilter;
    }

    /// <summary>
    /// 销毁组件时清理事件订阅
    /// </summary>
    private void OnDestroy()
    {
        Physics.ContactModifyEvent -= OneWayFilter;
    }

    /// <summary>
    /// 处理物理接触修改事件，实现单向墙壁逻辑
    /// </summary>
    /// <param name="scene">发生接触的物理场景</param>
    /// <param name="pairs">可修改的接触对数组</param>
    private void OneWayFilter(PhysicsScene scene, NativeArray<ModifiableContactPair> pairs)
    {
        // 遍历所有接触对
        foreach (var pair in pairs)
        {
            // 遍历当前接触对中的所有接触点
            for (int i = 0; i < pair.contactCount; ++i)
            {
                Vector3 normal = pair.GetNormal(i);

                // 如果法线方向与允许通过方向的点积大于0，表示物体从允许方向接近
                // 此时忽略该接触，让物体穿过墙壁
                if (Vector3.Dot(normal, passDirection) > 0f)
                {
                    pair.IgnoreContact(i);
                }
            }
        }
    }
}