using System.Collections.Generic;
using Unity.Collections;
using Unity.Entities;
using VContainer;
using static _Content.Scripts.ECS.Streaming.SceneLoader.ELoadingAction;

namespace _Content.Scripts.ECS.Streaming.SceneLoader
{
    public partial class SceneActionSystem: SystemBase
    {
        private GameManager _gameManager;
        private Queue<(int index, ELoadingAction action)> _loadQueue;

        [Inject]
        public void Construct(GameManager gameManager)
        {
            _gameManager = gameManager;
        }

        protected override void OnCreate()
        {
            _loadQueue = new Queue<(int, ELoadingAction)>();
            RequireForUpdate<SceneReference>();
        }

        private void LoadScene(int index) => _loadQueue.Enqueue((index, LoadAll));
        private void UnLoadScene(int index) => _loadQueue.Enqueue((index, UnloadAll));
        

        protected override void OnUpdate()
        {
            if (_gameManager.loadWorld.state != None)
            {
                _loadQueue.Enqueue(_gameManager.loadWorld);
                _gameManager.loadWorld.state = None;
            }

            if (_loadQueue.Count <= 0) return;
            
            var sceneQuery = SystemAPI.QueryBuilder().WithAll<SceneReference>().Build();
            var scenes = sceneQuery.ToComponentDataArray<SceneReference>(Allocator.Temp);
            var entities = sceneQuery.ToEntityArray(Allocator.Temp);

            while (_loadQueue.Count > 0)
            {
                var load = _loadQueue.Dequeue();
                var scene = scenes[load.index];

                scene.loadingAction = load.action;
                EntityManager.SetComponentData(entities[load.index], scene);
            }
        }
    }
}