using System.Collections.Generic;
using Unity.Collections;
using Unity.Entities;
using Unity.Entities.Serialization;
using Unity.Scenes;
using UnityEditor;
using UnityEngine;

namespace _Content.Scripts.ECS.Streaming.SceneLoader
{
    public class SceneLoaderAuthoring: MonoBehaviour
    {
#if UNITY_EDITOR
        public List<SceneAsset> scenes;
        
        class Baker: Baker<SceneLoaderAuthoring>
        {
            public override void Bake(SceneLoaderAuthoring authoring)
            {
                foreach (var scene in authoring.scenes)
                {
                    DependsOn(scene);

                    if (scene == null) continue;
                    var entity = CreateAdditionalEntity(TransformUsageFlags.Dynamic, false, scene.name);
                    AddComponent(entity, new SceneReference
                    {
                        value = new EntitySceneReference(scene),
                        sceneName = scene.name,
                        streamingState = default,
                        entityScene = default,
                    });
                }
            }
        }
#endif
    }

    public enum ELoadingAction
    {
        None           = 0,
        LoadAll        = 1,
        LoadMeta       = 2,
        UnloadEntities = 4,
        UnloadAll      = 8,
        Loading        = 9,
    }

    public struct SceneReference: IComponentData
    {
        public EntitySceneReference            value;
        public FixedString128Bytes             sceneName;
        public ELoadingAction                  loadingAction;
        public SceneSystem.SceneStreamingState streamingState;

        public Entity                          entityScene;
    }
}