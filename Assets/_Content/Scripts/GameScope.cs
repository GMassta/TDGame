using _Content.Scripts.ECS.GameController;
using _Content.Scripts.ECS.Streaming.SceneLoader;
using _Content.Scripts.Settings;
using _Content.Scripts.Ui;
using _Content.Scripts.Ui.UiScreens;
using _Content.Scripts.Ui.UiScreens.Modules;
using MessagePipe;
using UnityEngine;
using UnityEngine.UIElements;
using VContainer;
using VContainer.Unity;

namespace _Content.Scripts
{
    public class GameScope: LifetimeScope
    {
        [SerializeField] private UIDocument uiDocument;
        [SerializeField] private LevelsSettings levelsSettings;
        
        protected override void Configure(IContainerBuilder builder)
        {
            var options = builder.RegisterMessagePipe();
            builder.RegisterMessageBroker<int>(options);

            RegisterUiElements(builder);
            builder.RegisterComponent(uiDocument);
            builder.RegisterComponent(levelsSettings);
            
            builder.Register<UiModuleFactory>(Lifetime.Singleton);
            builder.Register<UiScreenFactory>(Lifetime.Singleton);

            builder.RegisterEntryPoint<MainUi>().AsSelf();
            builder.RegisterEntryPoint<GameManager>().AsSelf();
            builder.RegisterEntryPoint<UiController>().AsSelf();

            RegisterEcsSystems(builder);
            base.Configure(builder);
        }

        private void RegisterEcsSystems(IContainerBuilder builder)
        {
            builder.RegisterSystemFromDefaultWorld<SceneActionSystem>();
            builder.RegisterSystemFromDefaultWorld<SelectGridCellSystem>();
            builder.RegisterSystemFromDefaultWorld<CameraControlSystem>();
            builder.RegisterSystemFromDefaultWorld<BuildTowerSystem>();
            builder.RegisterSystemFromDefaultWorld<GameOverSystem>();
            builder.RegisterSystemFromDefaultWorld<MoneySystem>();
        }

        private void RegisterUiElements(IContainerBuilder builder)
        {
            builder.Register<UiGame>(Lifetime.Singleton);
            builder.Register<UiPopup>(Lifetime.Singleton);
            builder.Register<UiDialog>(Lifetime.Singleton);
            builder.Register<UiEditor>(Lifetime.Singleton);
            builder.Register<UiMainMenu>(Lifetime.Singleton);
            builder.Register<UiLoadScreen>(Lifetime.Singleton);

            builder.Register<MapUi>(Lifetime.Singleton);
            builder.Register<LevelsUi>(Lifetime.Singleton);
        }
    }
}