using Unity.Burst;
using Unity.Entities;

[UpdateInGroup(typeof(FixedStepSimulationSystemGroup), OrderLast = true)]
public partial struct TickSystem : ISystem
{
    public struct FixedTick: IComponentData
    {
        public uint tick;
    }
    
    [BurstCompile]
    public void OnCreate(ref SystemState state)
    { }
    
    [BurstCompile]
    public void OnDestroy(ref SystemState state)
    { }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        if (!SystemAPI.HasSingleton<FixedTick>())
        {
            var entity = state.EntityManager.CreateEntity();
            state.EntityManager.AddComponent<FixedTick>(entity);
        }

        ref var fixedTick = ref SystemAPI.GetSingletonRW<FixedTick>().ValueRW;
        fixedTick.tick++;
    }
}