using Unity.Entities;
using Unity.Mathematics;
using Unity.Physics;
using Unity.Physics.Authoring;
using UnityEngine;

// This MonoBehaviour is used for authoring player physics data in the editor.
public class PlayerInputAuthoring : MonoBehaviour
{
    public float radius = 0.5f;
    public float mass = 1f;
}

// This baker converts the authoring MonoBehaviour into ECS components.
public class PlayerInputBaker : Baker<PlayerInputAuthoring>
{
    public override void Bake(PlayerInputAuthoring authoring)
    {
        var entity = GetEntity(TransformUsageFlags.Dynamic);

        // Create a DOTS Physics sphere collider
        var sphereCollider = Unity.Physics.SphereCollider.Create(
            new Unity.Physics.SphereGeometry
            {
                Center = float3.zero,
                Radius = authoring.radius
            },
            new Unity.Physics.CollisionFilter
            {
                BelongsTo = ~0u,    // Collides with everything
                CollidesWith = ~0u,
                GroupIndex = 0
            },
            new Unity.Physics.Material
            {
                Friction = 0.5f,
                Restitution = 0f
            }
        );

        // Use the collider’s mass properties
        var physicsMass = Unity.Physics.PhysicsMass.CreateDynamic(
            sphereCollider.Value.MassProperties, authoring.mass
        );

        // Add DOTS physics components
        AddComponent(entity, new Unity.Physics.PhysicsCollider { Value = sphereCollider });
        AddComponent(entity, physicsMass);
        AddComponent<PhysicsVelocity>(entity);
        AddComponent(entity, new Unity.Physics.PhysicsDamping
        {
            Linear = 0.1f,
            Angular = 0.1f
        });

        // Add a tag so we can identify the player in systems
        AddComponent<PlayerTag>(entity);
    }
}

// A simple tag to identify the player entity
public struct PlayerTag2 : IComponentData { }
