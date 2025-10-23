using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using Unity.Physics;
using Unity.Physics.Systems;
using UnityEngine;

[BurstCompile]
[UpdateInGroup(typeof(FixedStepSimulationSystemGroup))] // runs at fixed timestep
[UpdateAfter(typeof(BuildPhysicsWorld))]                // ensures physics world exists
public partial struct PlayerMovementSystem : ISystem
{
    private float3 _cameraForward;
    private float3 _cameraRight;

    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<PlayerTag>();
    }

    public void OnUpdate(ref SystemState state)
    {
        // --- Camera direction ---
        var cam = Camera.main;
        if (cam == null) return;

        var camForward = cam.transform.forward;
        var camRight = cam.transform.right;
        camForward.y = 0;
        camRight.y = 0;
        _cameraForward = math.normalizesafe(camForward);
        _cameraRight = math.normalizesafe(camRight);

        // --- Input ---
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        bool jump = Input.GetKey(KeyCode.Space);

        float3 moveDir = math.normalizesafe(_cameraForward * v + _cameraRight * h);

        var physicsWorld = SystemAPI.GetSingleton<PhysicsWorldSingleton>().PhysicsWorld;

        foreach (var (player, transform, vel, collider) in
                 SystemAPI.Query<RefRO<Player>, RefRO<LocalTransform>, RefRW<PhysicsVelocity>, RefRO<PhysicsCollider>>()
                 .WithAll<PlayerTag>())
        {
            var velocity = vel.ValueRO.Linear;

            bool grounded = CheckGrounded(physicsWorld, transform.ValueRO.Position, collider.ValueRO);

            // Horizontal movement
            float3 desiredVel = moveDir * player.ValueRO.Speed;
            velocity.x = math.lerp(velocity.x, desiredVel.x, 0.2f);
            velocity.z = math.lerp(velocity.z, desiredVel.z, 0.2f);

            // Jump
            if (grounded && jump)
                velocity.y = player.ValueRO.JumpForce;

            vel.ValueRW.Linear = velocity;
        }
    }

    private bool CheckGrounded(in PhysicsWorld world, float3 pos, in PhysicsCollider collider)
    {
        var input = new RaycastInput
        {
            Start = pos,
            End = pos + new float3(0, -0.6f, 0),
            Filter = collider.Value.Value.Filter
        };

        return world.CastRay(input);
    }
}
