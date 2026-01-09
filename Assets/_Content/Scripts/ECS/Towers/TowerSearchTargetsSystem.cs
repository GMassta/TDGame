using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using UnityEngine;

namespace _Content.Scripts.ECS.Towers
{
    public partial struct TowerSearchTargetsSystem : ISystem
    {
        [BurstCompile]
        public void OnCreate(ref SystemState state)
        {
            state.RequireForUpdate<Tower>();
        }
        
        [BurstCompile]
        public void OnDestroy(ref SystemState state) {}

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            //Debug
            foreach (var (tower, transform) in 
                     SystemAPI.Query<RefRO<Tower>, RefRO<LocalTransform>>())
            {
                if(tower.ValueRO.Target == Entity.Null) continue;
                if(!SystemAPI.HasComponent<LocalTransform>(tower.ValueRO.Target)) continue;

                var targetTransform = SystemAPI.GetComponent<LocalTransform>(tower.ValueRO.Target);
                var p1 = transform.ValueRO.Position;
                var p2 = targetTransform.Position;

                p1.y = 2;
                p2.y = 2;
                
                Debug.DrawLine(p1, p2);
            }
            //End
            
            var query = SystemAPI.QueryBuilder().WithAll<Enemy, Health, WalkingDistance, LocalTransform>().Build();
            var enemyEntities = query.ToEntityArray(Allocator.TempJob);
            var enemyTransforms = query.ToComponentDataArray<LocalTransform>(Allocator.TempJob);

            var walkedData = query.ToComponentDataArray<WalkingDistance>(Allocator.TempJob);
            
            var job = new SearchTargetsJob
            {
                EnemyEntities = enemyEntities,
                Transforms = enemyTransforms,
                WalkedData = walkedData,
            };
            state.Dependency = job.Schedule(state.Dependency);
        }
        
        [BurstCompile]
        private partial struct SearchTargetsJob: IJobEntity
        {
            [ReadOnly]
            public NativeArray<Entity> EnemyEntities;
            [ReadOnly]
            public NativeArray<LocalTransform> Transforms; 
            [ReadOnly]
            public NativeArray<WalkingDistance> WalkedData; 
            
            private void Execute(Entity entity, ref Tower tower, in LocalTransform transform)
            {
                var enemiesInRadius = new NativeList<Entity>(Allocator.Temp);
                var firstEntity = Entity.Null;
                var lastEntity = Entity.Null;

                var maxDistance = 0f;
                var minDistance = float.MaxValue;

                var attackRadius = tower.AttackRadius;
                tower.Target = Entity.Null;
                
                for (var i = 0; i < Transforms.Length; i++)
                {
                    var p1 = transform.Position;
                    var p2 = Transforms[i].Position;

                    p1.y = 0;
                    p2.y = 0;
                    
                    var dist = math.distancesq(p1, p2);
                    if(dist > attackRadius * attackRadius) continue;
                    var enemy = EnemyEntities[i];
                    enemiesInRadius.Add(enemy);

                    var walked = WalkedData[i].Value;
                    if (walked > maxDistance)
                    {
                        maxDistance = walked;
                        firstEntity = enemy;
                    }

                    if (walked < minDistance)
                    {
                        minDistance = walked;
                        lastEntity = enemy;
                    }
                }

                //Пока беру первого попавшегося
                if (firstEntity != Entity.Null)
                {
                    tower.Target = firstEntity;
                }

                enemiesInRadius.Dispose();
            }
        }
    }
}