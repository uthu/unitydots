using Unity.Entities;
using Unity.Mathematics;

public struct PlayerInputData : IComponentData
{
    public float2 move;   // WASD movement
    public float2 look;   // Mouse delta
    public bool jump;     // Spacebar
}
