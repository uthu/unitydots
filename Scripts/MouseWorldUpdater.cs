using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

public class MouseWorldUpdater : MonoBehaviour
{
    EntityManager em;
    Entity mouseEntity;
    Plane groundPlane = new Plane(Vector3.up, 0f);

    void Start()
    {
        em = World.DefaultGameObjectInjectionWorld.EntityManager;
        mouseEntity = em.CreateEntity(typeof(MouseWorldPosition));
    }

    void Update()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if (groundPlane.Raycast(ray, out float enter))
        {
            Vector3 world = ray.GetPoint(enter);
            em.SetComponentData(mouseEntity, new MouseWorldPosition { Position = world });
        }
    }
}

public struct MouseWorldPosition : IComponentData
{
    public float3 Position;
}
