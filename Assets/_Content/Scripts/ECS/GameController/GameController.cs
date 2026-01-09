using Unity.Entities;
using Unity.Mathematics;

public struct GameController : IComponentData
{
    public float2 MoveCamera;
    public float2 ClickToPoint;
}