using Unity.Burst;
using Unity.Entities;

public partial struct DeadSystem : ISystem
{
    [BurstCompile]
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<Dead>();
    }

    [BurstCompile]
    public void OnDestroy(ref SystemState state)
    {
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        var ecb = SystemAPI.GetSingleton<EndSimulationEntityCommandBufferSystem.Singleton>()
            .CreateCommandBuffer(state.WorldUnmanaged);
        
        foreach (var (dead, entity) in SystemAPI.Query<RefRO<Dead>>().WithEntityAccess())
        {
            ecb.DestroyEntity(entity);
        }
    }
}