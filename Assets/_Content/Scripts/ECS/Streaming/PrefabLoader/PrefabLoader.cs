using Unity.Entities;
using Unity.Entities.Serialization;

namespace _Content.Scripts.ECS.Streaming.PrefabLoader
{
    public struct PrefabReference : IComponentData
    {
        public EntityPrefabReference Prefab;
    }

    public struct Loading : IComponentData
    {
        public Entity EntityPrefab;
        public Entity EntityPrefabInstance;
    }
}