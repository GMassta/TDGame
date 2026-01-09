using _Content.Scripts.Ui;
using Unity.Entities;
using VContainer;

namespace _Content.Scripts.ECS.GameController
{
    public partial class GameOverSystem : SystemBase
    {
        [Inject]
        private UiController controller;
        
        protected override void OnCreate()
        {
            RequireForUpdate<GameOver>();
        }

        protected override void OnUpdate()
        {
            //камера в исходное положение (зум, позиция)
            //отключаю или уничтожаю все башни игрока
            //отключаю управление игрой
            //скрываю игровые окна
            controller.CloseGameWindows?.Invoke();
            //показываю окно GameOver
            controller.ShowGameOver?.Invoke(true);
            EntityManager.RemoveComponent<GameOver>(SystemAPI.GetSingletonEntity<GameOver>());
        }
    }
}