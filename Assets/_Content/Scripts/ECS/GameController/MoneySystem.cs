using _Content.Scripts.Ui;
using Unity.Entities;
using VContainer;

    public partial class MoneySystem : SystemBase
    {
        [Inject]
        private UiController controller;

        protected override void OnCreate()
        {
            RequireForUpdate<GameData>();
        }

        protected override void OnUpdate()
        {
            if(controller == null) return;
            
            var data = SystemAPI.GetSingleton<GameData>();
            controller.SetMoney(UiController.EMoneyCmd.Set, data.Money);
        }
    }