using System;
using Unity.Collections;
using UnityEngine;

/// <summary>
/// 传送带测试组件，用于创建一个球体并对其施加传送带效果
/// </summary>
public class ConveyorTest : MonoBehaviour
{
    /// <summary>
    /// 传送带方向和速度向量
    /// </summary>
    public Vector3 conveyorDirection = Vector3.right * 5f;

    /// <summary>
    /// 球体生成位置
    /// </summary>
    public Vector3 spawnPosition = new(0, 2f, 0);

    /// <summary>
    /// 传送带作用区域半径
    /// </summary>
    public float conveyorZoneRadius = 5f;

    /// <summary>
    /// 球体预制体对象
    /// </summary>
    public GameObject ballPrefab;

    /// <summary>
    /// 当脚本启用时调用，初始化球体并订阅物理接触修改事件
    /// </summary>
    private void OnEnable()
    {
        var ball = Instantiate(ballPrefab);
        ball.transform.position = spawnPosition;
        var sphereCollider = ball.GetComponent<SphereCollider>();
        if (sphereCollider == null)
            sphereCollider = ball.AddComponent<SphereCollider>();
        sphereCollider.hasModifiableContacts = true;

        Physics.ContactModifyEvent += ConveyorEffect;
    }

    /// <summary>
    /// 当脚本禁用时调用，取消订阅物理接触修改事件
    /// </summary>
    private void OnDisable()
    {
        Physics.ContactModifyEvent -= ConveyorEffect;
    }

    /// <summary>
    /// 处理物理接触修改事件，为在传送带区域内接触点设置目标速度
    /// </summary>
    /// <param name="scene">物理场景</param>
    /// <param name="pairs">可修改的接触对数组</param>
    private void ConveyorEffect(PhysicsScene scene, NativeArray<ModifiableContactPair> pairs)
    {
        // 遍历所有接触对
        foreach (ModifiableContactPair pair in pairs)
        {
            // 遍历当前接触对中的所有接触点
            for (int i = 0; i < pair.contactCount; ++i)
            {
                Vector3 contactPoint = pair.GetPoint(i);

                // 检查接触点是否在传送带作用区域内
                if (Vector3.Distance(contactPoint, Vector3.zero) < conveyorZoneRadius)
                {
                    // 为接触点设置目标速度
                    pair.SetTargetVelocity(i, conveyorDirection);
                }
            }
        }
    }
}