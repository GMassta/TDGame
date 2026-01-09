using _Content.Scripts.Ui.CustomUi;
using Cysharp.Threading.Tasks;
using UnityEngine.AddressableAssets;
using UnityEngine.UIElements;

namespace _Content.Scripts.Ui.UiScreens
{
    public class UiDialog: IUiScreen
    {
        private readonly string UI_ASSET = "Ui_Dialog";
        private readonly string STYLE_ASSET = "Style_Dialog";
        
        public VisualElement UiView { get; private set; }
        public StyleSheet UiStyle { get; private set; }

        public Dialog dialog;
        public async UniTask Init()
        {
            var tree = await Addressables.LoadAssetAsync<VisualTreeAsset>(UI_ASSET);
            UiStyle = await Addressables.LoadAssetAsync<StyleSheet>(STYLE_ASSET);
            UiView = tree.Instantiate()[0];

            dialog = UiView.Q<Dialog>();
        }

        public void Dispose()
        {
            Addressables.Release(UiStyle);
        }
    }
}