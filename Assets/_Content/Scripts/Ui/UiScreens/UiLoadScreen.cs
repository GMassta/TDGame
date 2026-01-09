using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine.AddressableAssets;
using UnityEngine.UIElements;

namespace _Content.Scripts.Ui.UiScreens
{
    public class UiLoadScreen: IUiScreen
    {
        private readonly string UI_ASSET = "Ui_LoadScreen";
        private readonly string STYLE_ASSET = "Style_Loader";

        private ProgressBar progressBar;
        
        public VisualElement UiView { get; private set; }
        public StyleSheet UiStyle { get; private set; }

        public async UniTask Init()
        {
            var tree = await Addressables.LoadAssetAsync<VisualTreeAsset>(UI_ASSET);
            UiStyle = await Addressables.LoadAssetAsync<StyleSheet>(STYLE_ASSET);
            UiView = tree.Instantiate()[0];

            progressBar = UiView.Q<ProgressBar>();
            SetProgress(0);
        }

        public async UniTask SetProgress(float progress)
        {
            if (progress == 0)
            {
                progressBar.value = 0;
                return;
            }
            
            DOTween.KillAll();
            DOTween.To(() => progressBar.value, x => progressBar.value = x, progress, .5f);
        }

        public void Dispose()
        {
            Addressables.Release(UiStyle);
            //Addressables.ReleaseInstance(UiView);
        }
    }
}