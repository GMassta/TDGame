using EcsScripts.HybridObjects;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.AddressableAssets;

public class EnemyAuthoring : MonoBehaviour
{
    [SerializeField] private AssetReference prefab;
    [SerializeField] private float damage = 1;
    [SerializeField] private float health = 10;
    [SerializeField] private int money = 10;
    private class EnemyAuthoringBaker : Baker<EnemyAuthoring>
    {
        public override void Bake(EnemyAuthoring authoring)
        {
            var entity = GetEntity(TransformUsageFlags.Dynamic);
            AddComponentObject(entity, new HybridObjectPrefab
            {
                PrefabUid = authoring.prefab.AssetGUID
            });
            AddComponent<FollowToEntity>(entity);
            AddComponent(entity, new Enemy
            {
                Damage = authoring.damage
            });
            AddComponent(entity, new Health
            {
                CurrentValue = authoring.health,
                MaxValue = authoring.health
            });
            
            AddComponent(entity, new EnemyMoney {Value = authoring.money});
            
            AddComponent<WalkingDistance>(entity);
        }
    }
}

public struct Enemy : IComponentData
{
    public float Damage;
}

public struct MoveByWaypoint : IComponentData
{
    public Entity Waypoint;

    public float3 NextPointNoise;
    public float3 LastPoint;
    
    public float MaxNoiseValue;
    public float MoveTime;
    public float Elapsed;
    public int NextPoint;
}

public struct WalkingDistance : IComponentData
{
    public float Value;
}

public struct EnemyMoney : IComponentData
{
    public int Value;
}