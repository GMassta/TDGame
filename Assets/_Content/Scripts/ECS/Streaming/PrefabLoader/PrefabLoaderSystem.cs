using Unity.Collections;
using Unity.Entities;
using Unity.Scenes;

namespace _Content.Scripts.ECS.Streaming.PrefabLoader
{
    public partial struct PrefabLoaderSystem: ISystem
    {
        public void OnCreate(ref SystemState state)
        {
            state.RequireForUpdate<PrefabReference>();
        }

        public void OnUpdate(ref SystemState state)
        {
            var notLoadingQuery = SystemAPI.QueryBuilder().WithAll<PrefabReference>()
                .WithNone<Loading>().Build();

            foreach (var entity in notLoadingQuery.ToEntityArray(Allocator.Temp))
                state.EntityManager.AddComponentData(entity, new Loading());

            var query = SystemAPI.QueryBuilder().WithAll<PrefabReference, Loading>().Build();
            var entityArray = query.ToEntityArray(Allocator.Temp);
            var referencesArray = query.ToComponentDataArray<PrefabReference>(Allocator.Temp);
            var loadingArray = query.ToComponentDataArray<Loading>(Allocator.Temp);

            for (var i = 0; i < referencesArray.Length; i++)
            {
                var refs = referencesArray[i];
                var loading = loadingArray[i];

                if (refs.Prefab.IsReferenceValid)
                {
                    if (loading.EntityPrefab == Entity.Null)
                    {
                        loading.EntityPrefab = SceneSystem.LoadPrefabAsync(state.WorldUnmanaged, refs.Prefab);
                    } 
                    else if (loading.EntityPrefabInstance == Entity.Null &&
                             SceneSystem.GetSceneStreamingState(state.WorldUnmanaged, loading.EntityPrefab) ==
                             SceneSystem.SceneStreamingState.LoadedSuccessfully)
                    {
                        var prefabRoot = state.EntityManager.GetComponentData<PrefabRoot>(loading.EntityPrefab);
                        loading.EntityPrefabInstance = state.EntityManager.Instantiate(prefabRoot.Root);
                    }
                    
                    state.EntityManager.SetComponentData(entityArray[i], loading);
                }
            }            
        }
    }
}