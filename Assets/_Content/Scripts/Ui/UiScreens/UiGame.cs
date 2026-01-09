using System;
using _Content.Scripts.Ui.CustomUi;
using _Content.Scripts.Ui.UiScreens.Modules;
using Cysharp.Threading.Tasks;
using UnityEngine.AddressableAssets;
using UnityEngine.UIElements;
using VContainer;

namespace _Content.Scripts.Ui.UiScreens
{
    public class UiGame: IUiScreen
    {
        private readonly string UI_ASSET = "Ui_GameUi";
        private readonly string STYLE_ASSET = "Style_GameUi";
        
        public VisualElement UiView { get; private set; }
        public StyleSheet UiStyle { get; private set; }

        [Inject] private UiModuleFactory moduleFactory;
        [Inject] private UiController controller;
        
        private MapUi _mapUi;
        private UiPopup _popup;
        private IconWithNum _money;
        private VisualElement _gameOver;
        
        public async UniTask Init()
        {
            var tree = await Addressables.LoadAssetAsync<VisualTreeAsset>(UI_ASSET);
            UiStyle = await Addressables.LoadAssetAsync<StyleSheet>(STYLE_ASSET);
            UiView = tree.Instantiate()[0];

            _mapUi = moduleFactory.Create<MapUi>(UiView.Q<VisualElement>("GameUi"));
            _popup = moduleFactory.Create<UiPopup>(UiView.Q<VisualElement>("PopUp"));
            _gameOver = UiView.Q<VisualElement>("GameOver");
            _money = UiView.Q<IconWithNum>("Money");

            controller.OnSetMoney += SetMoney;
            controller.OnSetMoney += _mapUi.SetMoney;
        }

        private void SetMoney(UiController.EMoneyCmd cmd, int value)
        {
            switch (cmd)
            {
                case UiController.EMoneyCmd.Set   : _money.SetValue(value); break;
                case UiController.EMoneyCmd.Add   : _money.AddValue(value); break;
                case UiController.EMoneyCmd.Remove: _money.RemoveValue(value); break;
            }
        }

        public void Dispose()
        {
            Addressables.Release(UiStyle);
        }
    }
}