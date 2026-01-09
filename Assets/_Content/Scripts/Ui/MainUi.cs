using System.Collections.Generic;
using _Content.Scripts.Ui.UiScreens;
using Cysharp.Threading.Tasks;
using UnityEngine.AddressableAssets;
using UnityEngine.UIElements;
using VContainer.Unity;
using VContainer;

namespace _Content.Scripts.Ui
{
    public class MainUi: IInitializable
    {
        private readonly UIDocument _document;

        private VisualElement _root;
        private VisualElement _miniLoader;
        
        private List<VisualElement> _layers;
        private List<IUiScreen> currentScreens;

        [Inject] private UiScreenFactory screenFactory;

        public MainUi(UIDocument document)
        {
            _document = document;
            currentScreens = new List<IUiScreen>();
        }

        public bool IsCurrent<T>(out T screen) where T : IUiScreen
        {
            screen = default;
            
            // if (currentScreen is not T) return false;
            // screen = (T)currentScreen;
            return true;
        }

        public void Initialize()
        {
            _root = _document.rootVisualElement;
            
            _layers = new List<VisualElement>
            {
                _root.Q<VisualElement>("layer1"),
                _root.Q<VisualElement>("layer2")
            };

            _root.styleSheets.Add(Addressables.LoadAssetAsync<StyleSheet>("Style_MiniLoader")
                .WaitForCompletion());
            _miniLoader = Addressables.LoadAssetAsync<VisualTreeAsset>("Ui_MiniLoader")
                .WaitForCompletion().Instantiate()[0];
        }

        public async UniTask<T> Get<T>(UniTask preloadTask, bool removeLast = true, int index = 0) where T: IUiScreen
        {
            if (removeLast && currentScreens != null)
            {
                foreach (var currentScreen in currentScreens)
                {
                    if(currentScreen == null) continue;

                    var layer = currentScreen.UiView.parent;
                    if(layer == null) continue;
                    
                    layer.Remove(currentScreen.UiView);
                    if (currentScreen.UiStyle && layer.styleSheets.Contains(currentScreen.UiStyle))
                        layer.styleSheets.Remove(currentScreen.UiStyle);

                    currentScreen.Dispose();
                }
                
                currentScreens.Clear();
            }

            _layers[0].Add(_miniLoader);

            await preloadTask;
            var current = screenFactory.Create<T>();
            await current.Init();
            
            _layers[0].Remove(_miniLoader);
            _layers[index].Add(current.UiView);
            if(current.UiStyle)
                _layers[index].styleSheets.Add(current.UiStyle);

            currentScreens.Add(current);
            return (T)current;
        }
    }
}