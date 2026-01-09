using System;
using Unity.Entities;
using UnityEngine;

public class TowersPrefabsAuthoring : MonoBehaviour
{
    [Serializable]
    public struct TowerPrefab
    {
        public ETowerType type;
        public GameObject prefab;
    }
    
    public TowerPrefab[] prefabs;
    private class TowersPrefabsAuthoringBaker : Baker<TowersPrefabsAuthoring>
    {
        public override void Bake(TowersPrefabsAuthoring authoring)
        {
            var entity = GetEntity(TransformUsageFlags.None);
            var buffer = AddBuffer<TowerPrefabs>(entity);

            var prefabs = authoring.prefabs;
            foreach (var tp in prefabs)
            {
                buffer.Add(new TowerPrefabs
                {
                    Prefab = GetEntity(tp.prefab, TransformUsageFlags.Dynamic),
                    Type = tp.type,
                });
            }
        }
    }
}

public struct TowerPrefabs: IBufferElementData
{
    public Entity Prefab;
    public ETowerType Type;
}