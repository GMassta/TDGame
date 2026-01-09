using System;
using System.Collections.Generic;
using Unity.Entities;
using UnityEngine;

public class EnemiesSpawnAuthoring : MonoBehaviour
{
    [Serializable]
    private struct Wave
    {
        [Header("Wave settings")]
        public List<SpawnData> data;
        public float delay;
        [Space(5)]
        public bool disable;
    }
        
    [Serializable]
    private struct SpawnData
    {
        public GameObject prefab;
        public float period;
        public float delay;
        public int count;

        public List<Transform> dataSpawnPoints;
        public bool createImmediately;
    }

    [SerializeField] private List<Wave> waves;
    
    private class EnemiesSpawnAuthoringBaker : Baker<EnemiesSpawnAuthoring>
    {
        public override void Bake(EnemiesSpawnAuthoring authoring)
        {
            var spawnerEntity = GetEntity(TransformUsageFlags.None);
            AddComponent<EnemiesSpawner>(spawnerEntity);
            AddComponent<AliveSpawnedObjectsCount>(spawnerEntity);

            var wavesCount = 0;
            for (var i = 0; i < authoring.waves.Count; i++)
            {
                var entity = CreateAdditionalEntity(TransformUsageFlags.None);
                var wave = authoring.waves[i];
                if (wave.disable) continue;
                wavesCount++;
                    
                AddComponent(entity, new SpawnerWave
                {
                    WaveIndex = i,
                });

                var spawnData = AddBuffer<SpawnerData>(entity);
                foreach (var data in wave.data)
                {
                    var pointsEntity = (data.dataSpawnPoints.Count > 0)
                        ? CreateAdditionalEntity(TransformUsageFlags.None)
                        : Entity.Null;
                        
                    spawnData.Add(new SpawnerData
                    {
                        Prefab = GetEntity(data.prefab, TransformUsageFlags.None),
                        Period = data.period,
                        Count = data.count,
                        Delay = data.delay
                    });
                }
            }
        }
    }
}

public struct EnemiesSpawner : IComponentData
{
    public Entity CurrentWaveEntity;
}

public struct SetNextWaveEvent : IComponentData { }

public struct SpawnerWave : IComponentData
{
    public int WaveIndex;
}

public struct AliveSpawnedObjectsCount : IComponentData
{
    public int Value;
}

public struct SpawnerData : IBufferElementData
{
    public Entity Prefab;
    public double Period;
    public double Delay;
    public int Count;

    public double Timer;
}