using Unity.Entities;
using Unity.Mathematics;

public struct Waypoint : IComponentData
{ }

public struct CreateWaypoints : IComponentData
{ }

public struct WaypointData : IBufferElementData
{
    public float3 Point;
}