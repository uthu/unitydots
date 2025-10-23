using Unity.Burst;
using Unity.Entities;
using Unity.Transforms;
using Unity.Mathematics;

partial struct UpdateTargetPositionSystem : ISystem
{
    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        // Get the Player's position
        float3 playerPosition = float3.zero;
        foreach (var (transform, player) in SystemAPI.Query<RefRO<LocalTransform>, RefRO<Player>>())
        {
            playerPosition = transform.ValueRO.Position;
            break; // only one player
        }

        // Update all units with a target + UnitMover
        foreach (var (unitMover, target) in SystemAPI.Query<RefRW<UnitMover>, RefRO<Target>>())
        {
            if (target.ValueRO.targetEntity != Entity.Null)
            {
                unitMover.ValueRW.targetPosition = playerPosition;
            }
        }
    }
}
