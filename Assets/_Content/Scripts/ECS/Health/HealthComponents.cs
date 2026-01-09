using Unity.Entities;

public struct Dead : IComponentData { }

public struct Health : IComponentData
{
    public float MaxValue;
    public float CurrentValue;
}

public struct Damage : IComponentData
{
    public float Value;
}