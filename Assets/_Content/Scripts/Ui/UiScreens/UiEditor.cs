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
    public class UiEditor: IUiScreen
    {
        private readonly string UI_ASSET = "Ui_Editor";
        private readonly string STYLE_ASSET = "Style_Editor";
        
        public VisualElement UiView { get; private set; }
        public StyleSheet UiStyle { get; private set; }

        [Inject] private UiModuleFactory moduleFactory;
        
        private MapUi _mapUi;
        
        public async UniTask Init()
        {
            var tree = await Addressables.LoadAssetAsync<VisualTreeAsset>(UI_ASSET);
            UiStyle = await Addressables.LoadAssetAsync<StyleSheet>(STYLE_ASSET);
            UiView = tree.Instantiate()[0];

            _mapUi = moduleFactory.Create<MapUi>(UiView);
        }
        
        public void Dispose()
        {
            Addressables.Release(UiStyle);
        }
    }
}