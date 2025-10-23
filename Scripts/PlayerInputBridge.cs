using UnityEngine;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine.InputSystem; // Unity Input System package

public class PlayerInputBridge : MonoBehaviour
{
    private World world;
    private EntityManager entityManager;
    private Entity playerEntity;

    void Start()
    {
        world = World.DefaultGameObjectInjectionWorld;
        entityManager = world.EntityManager;
    }

    void Update()
    {
        if (!entityManager.Exists(playerEntity))
        {
            // Try to find the Player entity
            var query = entityManager.CreateEntityQuery(typeof(Player));
            if (!query.IsEmpty)
            {
                playerEntity = query.GetSingletonEntity();
            }
        }

        if (playerEntity == Entity.Null)
            return;

        // Read Unity Input System values
        Vector2 move = Keyboard.current != null
            ? new Vector2(
                (Keyboard.current.aKey.isPressed ? -1 : 0) + (Keyboard.current.dKey.isPressed ? 1 : 0),
                (Keyboard.current.sKey.isPressed ? -1 : 0) + (Keyboard.current.wKey.isPressed ? 1 : 0))
            : Vector2.zero;

        Vector2 look = Mouse.current != null
            ? Mouse.current.delta.ReadValue()
            : Vector2.zero;

        bool jump = Keyboard.current != null && Keyboard.current.spaceKey.isPressed;

        // Write into ECS component
        if (entityManager.HasComponent<PlayerInputData>(playerEntity))
        {
            entityManager.SetComponentData(playerEntity, new PlayerInputData
            {
                move = new float2(move.x, move.y),
                look = new float2(look.x, look.y),
                jump = jump
            });
        }

    }
}
