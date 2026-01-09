using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

public class MissileAuthoring : MonoBehaviour
{
    private class MissileAuthoringBaker : Baker<MissileAuthoring>
    {
        public override void Bake(MissileAuthoring authoring)
        {
            var entity = GetEntity(TransformUsageFlags.Dynamic);
            AddComponent<ArrowMissileTag>(entity);
        }
    }
}

public struct ArrowMissileTag : IComponentData { }

public struct Missile : IComponentData
{
    public Entity Target;
    public float Damage;
    public float DestroyTime;

    public float3 From;
    public float3 To;
    public float3 LastPosition;

    public float FlyTime;
    public float ElapsedTime;
}

public struct DestroyMissile : IComponentData
{
    public float DestroyTime;
    public float ElapsedTime;
}