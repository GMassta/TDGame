using Unity.Entities;
using Unity.Entities.Serialization;
using UnityEngine;
using UnityEngine.Serialization;

namespace _Content.Scripts.ECS.Streaming.PrefabSpawner
{
    //Создает нужное количество объектов из префаба на старте и удаляется

    public class PrefabSpawnerAuthoring: MonoBehaviour
    {
        [SerializeField] private EntityPrefabReference _prefabRef;
        [SerializeField] private int _count;

        class Baker : Baker<PrefabSpawnerAuthoring>
        {
            public override void Bake(PrefabSpawnerAuthoring authoring)
            {
                var entity = GetEntity(TransformUsageFlags.Dynamic);
                AddComponent(entity, new PrefabSpawner
                {
                    PrefabAddress = authoring._prefabRef,
                    Count = authoring._count,
                });
            }
        }
    }

    public struct PrefabSpawner : IComponentData
    {
        public EntityPrefabReference PrefabAddress;
        public int Count;
    }
}