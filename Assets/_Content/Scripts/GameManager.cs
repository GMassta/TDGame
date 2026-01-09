using System.Collections.Generic;
using _Content.Scripts.ECS.Streaming.SceneLoader;
using _Content.Scripts.Loader.Base;
using _Content.Scripts.Ui;
using _Content.Scripts.Ui.UiScreens;
using Cysharp.Threading.Tasks;
using VContainer.Unity;

namespace _Content.Scripts
{
    public class GameManager: IInitializable
    {
        private readonly MainUi _uiManager;
        private Queue<ALoadingOperation> _operations;
        
        public (int index, ELoadingAction state) loadWorld;
        private int lastLoadedScene;
        
        public GameManager(MainUi uiManager)
        {
            _uiManager = uiManager;
        }
        
        public void Initialize()
        {
            _operations = new Queue<ALoadingOperation>();
            Load().Forget();
        }
        
        private async UniTask Load()
        {
            var loader = await _uiManager.Get<UiLoadScreen>(default);

            while (_operations.Count > 0)
            {
                var operation = _operations.Dequeue();
                loader.SetProgress(0);
                
                await operation.Load(t => loader.SetProgress(t));
                loader.SetProgress(1);

                await UniTask.Yield();
            }

            await OpenMenuUi();
        }

        public async UniTask OpenMenuUi()
        {
            loadWorld = new(lastLoadedScene, ELoadingAction.UnloadAll);
            var menu = await _uiManager.Get<UiMainMenu>(default);
            var dialog = await _uiManager.Get<UiDialog>(default, false, 1);
        }

        public async UniTask OpenGameUi()
        {
            lastLoadedScene = 0;
            loadWorld = new(lastLoadedScene, ELoadingAction.LoadAll);
            var game = await _uiManager.Get<UiGame>(default);
            var dialog = await _uiManager.Get<UiDialog>(default, false, 1);
        }
        
        public async UniTask OpenEditorUi()
        {
            lastLoadedScene = 1;
            loadWorld = new(lastLoadedScene, ELoadingAction.LoadAll);
            var editor = await _uiManager.Get<UiEditor>(default);
        }
    }
}