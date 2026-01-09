using System;
using _Content.Scripts.ECS.Streaming.SceneLoader;
using _Content.Scripts.Ui.UiScreens.Modules;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine.AddressableAssets;
using UnityEngine.UIElements;
using VContainer;

namespace _Content.Scripts.Ui.UiScreens
{
    public class UiMainMenu: IUiScreen
    {
        private readonly string UI_ASSET = "Ui_MainMenu";
        private readonly string STYLE_ASSET = "Style_MainMenu";
        
        public VisualElement UiView { get; private set; }
        public StyleSheet UiStyle { get; private set; }
        
        [Inject] private UiModuleFactory moduleFactory;
        private LevelsUi _levels;
        
        public async UniTask Init()
        {
            var tree = await Addressables.LoadAssetAsync<VisualTreeAsset>(UI_ASSET);
            UiStyle = await Addressables.LoadAssetAsync<StyleSheet>(STYLE_ASSET);
            UiView = tree.Instantiate()[0];

            _levels = moduleFactory.Create<LevelsUi>(UiView.Q<VisualElement>("LevelsArea"));
        }
        
        public void Dispose()
        {
            Addressables.Release(UiStyle);
        }
    }
}