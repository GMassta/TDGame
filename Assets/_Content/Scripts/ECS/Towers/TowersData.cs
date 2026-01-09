using Unity.Entities;
using Unity.Mathematics;


public enum ETowerType
{
    Arrow
}

public struct Tower : IComponentData
{
    public Entity Target;
    public float AttackRadius;
    public float3 AttackOffset;
}

public struct HasTower : IComponentData
{
    public Entity Tower;
}

public struct MissileData : IComponentData
{
    public Entity ViewPrefab;
    public float HitMinDelay;
    public float HitMaxDelay;
    public float CurrentDelay;
    
    public float DamageMin;
    public float DamageMax;
}