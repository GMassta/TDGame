using Unity.Burst;
using Unity.Entities;

namespace _Content.Scripts.Events
{
    public partial struct EventActionSystem : ISystem
    {
        [BurstCompile]
        public void OnCreate(ref SystemState state)
        {
            state.RequireForUpdate(SystemAPI.QueryBuilder()
                .WithAll<EventComponent>()
                .WithAny<EventActionShowDialog>()
                .Build());
            
            state.RequireForUpdate(SystemAPI.QueryBuilder()
                .WithAny<GameEventStart>().Build());
        }

        [BurstCompile]
        public void OnDestroy(ref SystemState state) { }

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            foreach (var (eventData, entity) in SystemAPI.Query<RefRO<EventComponent>>().WithEntityAccess())
            {
                
            }
        }
    }
}