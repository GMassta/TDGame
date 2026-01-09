using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

public partial struct EnemiesSpawnSystem : ISystem
{
    [BurstCompile]
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<EnemiesSpawner>();
        state.RequireForUpdate<AliveSpawnedObjectsCount>();
    }
      
    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        // if(SystemAPI.HasSingleton<GamePause>()) return;


        var delta = SystemAPI.Time.DeltaTime;
        var ecb = new EntityCommandBuffer(Allocator.Temp);
        var spawnerEntity = SystemAPI.GetSingletonEntity<EnemiesSpawner>();
        ref var spawner = ref SystemAPI.GetComponentRW<EnemiesSpawner>(spawnerEntity).ValueRW;

        var random = new Random((uint)(SystemAPI.Time.ElapsedTime));
        
        var waypointsQuery = SystemAPI.QueryBuilder().WithAll<WaypointData>().Build();
        var waypointEntities = waypointsQuery.ToEntityArray(Allocator.Temp);

        if (spawner.CurrentWaveEntity == Entity.Null)
        {
            foreach (var (wave, entity) in SystemAPI
                         .Query<RefRO<SpawnerWave>>().WithEntityAccess())
            {
                if (wave.ValueRO.WaveIndex != 0) continue;
                spawner.CurrentWaveEntity = entity;
                ecb.AddComponent<SetNextWaveEvent>(spawnerEntity);
                break;
            }
        }
            
        if (spawner.CurrentWaveEntity != Entity.Null)
        {
            var wave = SystemAPI.GetComponentRW<SpawnerWave>(spawner.CurrentWaveEntity);
            var data = SystemAPI.GetBuffer<SpawnerData>(spawner.CurrentWaveEntity);
            var counter = SystemAPI.GetComponentRW<AliveSpawnedObjectsCount>(spawnerEntity);
            var waveIsComplete = true;

            for (var i = 0; i < data.Length; i++)
            {
                var spawnerData = data[i];

                if(spawnerData.Count <= 0) continue;
                waveIsComplete = false;
                    
                if (spawnerData.Delay <= 0)
                {
                    spawnerData.Timer += delta;
                    if (spawnerData.Timer > spawnerData.Period)
                    {
                        spawnerData.Timer = 0;
                        spawnerData.Count--;
                        
                        var waypoint = waypointEntities[random.NextInt(1000) % waypointEntities.Length];
                        var currentWaypoint = SystemAPI.GetBuffer<WaypointData>(waypoint)[0];
     
                        var newEntity = ecb.Instantiate(spawnerData.Prefab);
                        counter.ValueRW.Value++;

                        ecb.AddComponent(newEntity, new MoveByWaypoint
                        {
                            Waypoint = waypoint,
                            MaxNoiseValue = 1f,
                            MoveTime = 5,
                        });
                                
                        ecb.SetComponent(newEntity, LocalTransform.FromPosition(currentWaypoint.Point));
                    }
                }
                else
                {
                    spawnerData.Delay -= delta;
                }

                data[i] = spawnerData;
            }

            if (waveIsComplete)
            {
                spawner.CurrentWaveEntity = Entity.Null;

                foreach (var (spawnerWave, entity) in SystemAPI.Query<SpawnerWave>().WithEntityAccess())
                {
                    if (spawnerWave.WaveIndex != wave.ValueRO.WaveIndex + 1) continue;
                    ecb.AddComponent<SetNextWaveEvent>(spawnerEntity);
                    spawner.CurrentWaveEntity = entity;
                    break;
                }

                if (spawner.CurrentWaveEntity == Entity.Null) 
                    ecb.DestroyEntity(spawnerEntity);
            }
                
            ecb.Playback(state.EntityManager);
            ecb.Dispose();
        }
    }
}