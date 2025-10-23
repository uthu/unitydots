using Unity.Entities;
using Unity.Mathematics;

public struct CameraRotation : IComponentData
{
    public quaternion Value;
}
