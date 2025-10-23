using Unity.Entities;
using Unity.Mathematics;
using Unity.Physics;
using Unity.Physics.Authoring;
using UnityEngine;

[DisallowMultipleComponent]
public class PlayerAuthoring : MonoBehaviour
{
    [Header("Movement Settings")]
    public float Speed = 5f;
    public float JumpForce = 5f;

    [Header("Physics Settings")]
    public float ColliderRadius = 0.5f;
    public float Mass = 1f;
    public float LinearDamping = 0.1f;
    public float AngularDamping = 0.05f;
}

public class PlayerBaker : Baker<PlayerAuthoring>
{
    public override void Bake(PlayerAuthoring authoring)
    {
        var entity = GetEntity(TransformUsageFlags.Dynamic);

        // ---- Player movement component ----
        AddComponent(entity, new Player
        {
            Speed = authoring.Speed,
            JumpForce = authoring.JumpForce,
            IsGrounded = true
        });

        // ---- Physics collider ----
        var sphereCollider = Unity.Physics.SphereCollider.Create(
            new Unity.Physics.SphereGeometry
            {
                Center = float3.zero,
                Radius = authoring.ColliderRadius
            },
            new Unity.Physics.CollisionFilter
            {
                BelongsTo = ~0u,      // collide with everything
                CollidesWith = ~0u,
                GroupIndex = 0
            },
            new Unity.Physics.Material
            {
                Friction = 0.5f,
                Restitution = 0f
            }
        );

        // ---- Physics components ----
        AddComponent(entity, new PhysicsCollider { Value = sphereCollider });

        // use the collider’s mass properties
        var mass = PhysicsMass.CreateDynamic(sphereCollider.Value.MassProperties, authoring.Mass);
        AddComponent(entity, mass);

        AddComponent<PhysicsVelocity>(entity);
        AddComponent(entity, new PhysicsDamping
        {
            Linear = authoring.LinearDamping,
            Angular = authoring.AngularDamping
        });

        // ---- Tag to identify player entity ----
        AddComponent<PlayerTag>(entity);
    }
}

// ---- ECS Data ----
public struct Player : IComponentData
{
    public float Speed;
    public float JumpForce;
    public bool IsGrounded;
}

public struct PlayerTag : IComponentData { }
