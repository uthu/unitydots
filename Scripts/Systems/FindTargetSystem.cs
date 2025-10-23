using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Physics;
using Unity.Transforms;
using UnityEngine;

partial struct FindTargetSystem : ISystem
{


    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        // Get the player entity once
        Entity playerEntity = Entity.Null;
        foreach (var (player, entity) in SystemAPI.Query<RefRO<Player>>().WithEntityAccess())
        {
            playerEntity = entity;
            break; // only one player expected
        }

        if (playerEntity == Entity.Null)
            return; // no player in the world yet

        // Assign player as target for all entities that need one
        foreach (var target in SystemAPI.Query<RefRW<Target>>())
        {
            target.ValueRW.targetEntity = playerEntity;
        }
    }
}




