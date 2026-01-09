using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

public partial struct TowerAttackSystem : ISystem
{
    private Random _random;
    [BurstCompile]
    public void OnCreate(ref SystemState state)
    {
        _random = new Random(777);
    }

    [BurstCompile]
    public void OnDestroy(ref SystemState state)
    {
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        var delta = SystemAPI.Time.DeltaTime;
        var ecb = SystemAPI.GetSingleton<EndSimulationEntityCommandBufferSystem.Singleton>()
            .CreateCommandBuffer(state.WorldUnmanaged);
        
        foreach (var (tower, missile, transform) in 
                 SystemAPI.Query<RefRO<Tower>, RefRW<MissileData>, RefRO<LocalTransform>>())
        {
            var target = tower.ValueRO.Target;
            if(target == Entity.Null || !SystemAPI.HasComponent<LocalTransform>(target)) continue;
            var to = SystemAPI.GetComponent<LocalTransform>(target).Position;

            if (missile.ValueRO.CurrentDelay <= 0)
            {
                var damage = math.lerp(missile.ValueRO.DamageMin, missile.ValueRO.DamageMax, _random.NextFloat());
                missile.ValueRW.CurrentDelay = math.lerp(missile.ValueRO.HitMinDelay, missile.ValueRO.HitMaxDelay, _random.NextFloat());

                var view = ecb.Instantiate(missile.ValueRO.ViewPrefab);
                ecb.AddComponent(view, new Missile
                {
                    Damage = damage,
                    DestroyTime = 10,
                    ElapsedTime = 0,
                    FlyTime = missile.ValueRO.CurrentDelay,
                    From = transform.ValueRO.Position + tower.ValueRO.AttackOffset,
                    Target = target,
                    To = to,
                });
                continue;
            }

            missile.ValueRW.CurrentDelay -= delta;
        }
    }
}

[BurstCompile]
[WithAll(typeof(ArrowMissileTag))]
[WithOptions(EntityQueryOptions.IncludeDisabledEntities)]
public partial struct ArrowJob : IJobEntity
{
    public EntityCommandBuffer ECB;
    public float3 AttackFrom;
    public Entity Target;
    
    public float Damage;
    public float Duration;

    private static bool found = false;

    private void Execute(ref Missile missile)
    {
        missile.From = AttackFrom;
        missile.Damage = Damage;
    }
}