using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

public partial struct MissileSystem : ISystem
{
    [BurstCompile]
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate(SystemAPI.QueryBuilder().WithAll<Missile>().Build());
    }

    [BurstCompile]
    public void OnDestroy(ref SystemState state)
    {
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        var ecb = new EntityCommandBuffer(Allocator.Temp);
        var delta = SystemAPI.Time.DeltaTime;
        
        foreach (var (missile, transform, entity) in 
                 SystemAPI.Query<RefRW<Missile>, RefRW<LocalTransform>>().WithEntityAccess())
        {
            var target = missile.ValueRO.Target;
            var to = missile.ValueRO.To;
            
            if (target != Entity.Null && SystemAPI.HasComponent<LocalTransform>(target))
                to = SystemAPI.GetComponent<LocalTransform>(target).Position;
            
            
            var t = math.saturate(missile.ValueRO.ElapsedTime / missile.ValueRO.FlyTime); 
            var position = math.lerp(missile.ValueRO.From, to, t);
            position.y += math.sin(t * math.PI) * 2;
            var flyDir = position - missile.ValueRO.LastPosition;
            
            transform.ValueRW.Position = position;
            transform.ValueRW.Rotation = quaternion.LookRotationSafe(flyDir, math.up());

            missile.ValueRW.ElapsedTime += delta;
            missile.ValueRW.LastPosition = position;
            if(t < 1) continue;
            
            ecb.RemoveComponent<Missile>(entity);
            ecb.AddComponent(entity, new DestroyMissile { DestroyTime = missile.ValueRO.DestroyTime});
            
            if(target != Entity.Null && state.EntityManager.Exists(target))
                ecb.AddComponent(target, new Damage { Value = missile.ValueRO.Damage });
        }
        
        ecb.Playback(state.EntityManager);
        ecb.Dispose();
    }
}