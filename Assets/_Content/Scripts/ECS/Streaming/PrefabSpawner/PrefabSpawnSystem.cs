using _Content.Scripts.ECS.Streaming.PrefabLoader;
using Unity.Collections;
using Unity.Entities;
using Unity.Scenes;

namespace _Content.Scripts.ECS.Streaming.PrefabSpawner
{
    public partial struct PrefabSpawnSystem: ISystem
    {
        public void OnCreate(ref SystemState state)
        {
            state.RequireForUpdate<PrefabSpawner>();
        }

        public void OnUpdate(ref SystemState state)
        {
            var query = SystemAPI.QueryBuilder().WithAll<PrefabSpawner>().Build();
            var prefabArray = query.ToComponentDataArray<PrefabSpawner>(Allocator.Temp);
            var entities = query.ToEntityArray(Allocator.Temp);

            for(var e = 0; e < prefabArray.Length; e++)
            {
                var prefab = prefabArray[e];
                for (var i = 0; i < prefab.Count; i++)
                {
                    var entity = state.EntityManager.CreateEntity();
                    state.EntityManager.AddComponentData(entity, new PrefabReference()
                    {
                        Prefab = prefab.PrefabAddress,
                    });
                }

                state.EntityManager.RemoveComponent<PrefabSpawner>(entities[e]);
            }
        }
    }
}