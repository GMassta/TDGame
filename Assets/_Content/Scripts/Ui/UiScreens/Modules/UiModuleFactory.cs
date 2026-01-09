using UnityEngine.UIElements;
using VContainer;

namespace _Content.Scripts.Ui.UiScreens.Modules
{
    public class UiModuleFactory
    {
        private IObjectResolver _resolver;

        public UiModuleFactory(IObjectResolver resolver)
        {
            _resolver = resolver;
        }

        public T Create<T>(VisualElement root) where T: IUiModule
        {
            var uiModule = _resolver.Resolve<T>();
            uiModule.Init(root);
            return uiModule;
        }
    }
}