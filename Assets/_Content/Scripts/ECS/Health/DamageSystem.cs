using Unity.Burst;
using Unity.Collections;
using Unity.Entities;

public partial struct DamageSystem : ISystem
{
    [BurstCompile]
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate(SystemAPI.QueryBuilder().WithAll<Health, Damage>().Build());
    }

    [BurstCompile]
    public void OnDestroy(ref SystemState state)
    {
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        var ecb = new EntityCommandBuffer(Allocator.Temp);
        
        foreach (var (health, damage, entity) in 
                 SystemAPI.Query<RefRW<Health>, RefRO<Damage>>().WithEntityAccess())
        {
            health.ValueRW.CurrentValue -= damage.ValueRO.Value;
            if (health.ValueRO.CurrentValue <= 0)
            {
                health.ValueRW.CurrentValue = 0;
                ecb.AddComponent<Dead>(entity);
            }
            
            ecb.RemoveComponent<Damage>(entity);
        }
        
        ecb.Playback(state.EntityManager);
        ecb.Dispose();
    }
}