using System;
using Unity.Collections;
using UnityEngine;

public class OneWayWall : MonoBehaviour
{
    public Vector3 passDirection = Vector3.forward; // Objects can pass *through* the wall from -z to +z
    public Vector3 spawnPosition = new(0, 1f, -5f);

    public GameObject ballPrefab;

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

    private void OnDestroy()
    {
        Physics.ContactModifyEvent -= OneWayFilter;
    }

    private void OneWayFilter(PhysicsScene scene, NativeArray<ModifiableContactPair> pairs)
    {
        foreach (var pair in pairs)
        {
            for (int i = 0; i < pair.contactCount; ++i)
            {
                Vector3 normal = pair.GetNormal(i);

                // If dot(normal, passDirection) > 0f, object is approaching from "allowed" side
                if (Vector3.Dot(normal, passDirection) > 0f)
                {
                    pair.IgnoreContact(i);
                }
            }
        }
    }
}
