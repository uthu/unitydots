using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using UnityEngine;

public class PlayerSpawner : MonoBehaviour
{
    [Tooltip("Drag the converted Entity prefab here (from SubScene or converted prefab)")]
    public Entity playerPrefabEntity;

    [Tooltip("Optional spawn point transform")]
    public Transform spawnPoint;

    private EntityManager entityManager;

    void Start()
    {
        entityManager = World.DefaultGameObjectInjectionWorld.EntityManager;

        if (playerPrefabEntity == Entity.Null)
        {
            Debug.LogError("Player prefab entity not assigned! You must use a converted prefab.");
            return;
        }

        // Instantiate the player
        Entity player = entityManager.Instantiate(playerPrefabEntity);

        // Set position using LocalTransform
        var transform = entityManager.GetComponentData<LocalTransform>(player);

        float3 pos = spawnPoint != null
            ? new float3(spawnPoint.position.x, spawnPoint.position.y, spawnPoint.position.z)
            : float3.zero;

        transform.Position = pos;

        entityManager.SetComponentData(player, transform);
    }
}
