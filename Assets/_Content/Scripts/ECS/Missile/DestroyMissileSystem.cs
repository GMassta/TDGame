using Unity.Burst;
using Unity.Collections;
using Unity.Entities;

namespace _Content.Scripts.ECS.Missile
{
    public partial struct DestroyMissileSystem : ISystem
    {
        [BurstCompile]
        public void OnCreate(ref SystemState state)
        {
            state.RequireForUpdate<DestroyMissile>();
        }

        [BurstCompile]
        public void OnDestroy(ref SystemState state)
        {
        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            var delta = SystemAPI.Time.DeltaTime;
            var ecb = new EntityCommandBuffer(Allocator.Temp);
            
            foreach (var (destroy, entity) in 
                     SystemAPI.Query<RefRW<DestroyMissile>>().WithEntityAccess())
            {
                destroy.ValueRW.ElapsedTime += delta;
                if(destroy.ValueRO.ElapsedTime < destroy.ValueRO.DestroyTime) continue;
                
                ecb.DestroyEntity(entity);
            }
            
            ecb.Playback(state.EntityManager);
            ecb.Dispose();
        }
    }
}