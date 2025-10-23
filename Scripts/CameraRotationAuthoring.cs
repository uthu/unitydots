using Unity.Entities;
using UnityEngine;

public class CameraRotationAuthoring : MonoBehaviour
{
    class Baker : Baker<CameraRotationAuthoring>
    {
        public override void Bake(CameraRotationAuthoring authoring)
        {
            var entity = GetEntity(TransformUsageFlags.Dynamic);
            AddComponent(entity, new CameraRotation
            {
                Value = authoring.transform.rotation
            });
        }
    }
}
