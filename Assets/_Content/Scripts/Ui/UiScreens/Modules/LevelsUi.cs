using _Content.Scripts.ECS.Level;
using _Content.Scripts.Settings;
using _Content.Scripts.Ui.CustomUi;
using Cysharp.Threading.Tasks;
using Unity.Entities;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.UIElements;
using VContainer;

namespace _Content.Scripts.Ui.UiScreens.Modules
{
    public class LevelsUi: IUiModule
    {
        [Inject] private LevelsSettings _settings;
        [Inject] private GameManager _gameManager;
        
        public void Init(VisualElement root)
        {
            var scroll = root.Q<ScrollView>();
            var area = scroll.Q<VisualElement>("unity-content-container");

            AddSpace(area);
            
            foreach (var level in _settings.settings)
            {
                var newBtn = new LevelButton();
                newBtn.SetValue(level.name);
                newBtn.RegisterCallback<ClickEvent>(evt =>
                {
                    var manager = World.DefaultGameObjectInjectionWorld.EntityManager;
                    var levelComponent = new LevelLoader
                    {
                        JsonKey = level.levelFile.AssetGUID
                    };
                    manager.CreateSingleton(levelComponent);
                    
                    _gameManager.OpenGameUi().Forget();
                });
                area.Add(newBtn);
            }
            
            AddSpace(area);
        }

        private void AddSpace(VisualElement area)
        {
            var space = new VisualElement();
            space.AddToClassList("scroll_space");
            area.Add(space);
        }
    }
}