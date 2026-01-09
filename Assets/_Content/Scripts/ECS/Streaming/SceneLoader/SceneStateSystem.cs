using Unity.Collections;
using Unity.Entities;
using Unity.Scenes;

namespace _Content.Scripts.ECS.Streaming.SceneLoader
{
    [RequireMatchingQueriesForUpdate]
    [UpdateInGroup(typeof(FixedStepSimulationSystemGroup))]
    public partial struct SceneStateSystem: ISystem
    {
        public void OnCreate(ref SystemState state)
        {
            state.RequireForUpdate<SceneReference>();
        }
        
        public void OnUpdate(ref SystemState state)
        {
            var sceneQuery = SystemAPI.QueryBuilder().WithAll<SceneReference>().Build();
            var scenes = sceneQuery.ToComponentDataArray<SceneReference>(Allocator.Temp);

            for (var i = 0; i < scenes.Length; ++i)
            {
                var scene = scenes[i];
                scene.streamingState = SceneSystem.GetSceneStreamingState(state.WorldUnmanaged, scene.entityScene);

                switch (scene.loadingAction)
                {
                    case ELoadingAction.LoadAll:
                    case ELoadingAction.LoadMeta:
                    {
                        var loadParam = new SceneSystem.LoadParameters
                        {
                            AutoLoad = scene.loadingAction == ELoadingAction.LoadAll
                        };
                        if (scene.entityScene == default)
                        {
                            scene.entityScene =
                                SceneSystem.LoadSceneAsync(state.WorldUnmanaged, scene.value, loadParam);
                        }
                        else
                        {
                            SceneSystem.LoadSceneAsync(state.WorldUnmanaged, scene.entityScene, loadParam);
                        }

                        scene.loadingAction = ELoadingAction.Loading;
                        break;
                    }
                    case ELoadingAction.UnloadAll:
                    {
                        SceneSystem.UnloadScene(state.WorldUnmanaged, scene.entityScene,
                            SceneSystem.UnloadParameters.DestroyMetaEntities);
                        scene.entityScene = default;
                        scene.loadingAction = ELoadingAction.None;
                        break;
                    }
                    case ELoadingAction.UnloadEntities:
                    {
                        SceneSystem.UnloadScene(state.WorldUnmanaged, scene.entityScene);
                        scene.loadingAction = ELoadingAction.None;
                        break;
                    }

                    case ELoadingAction.Loading:
                    {
                        if (SceneSystem.IsSceneLoaded(state.WorldUnmanaged, scene.entityScene))
                        {
                            // SystemEvents.IsSceneLoaded?.Invoke(i);
                            scene.loadingAction = ELoadingAction.None;
                        }
                        break;
                    }
                }
                
                scenes[i] = scene;
            }
            
            sceneQuery.CopyFromComponentDataArray(scenes);
        }
    }
}