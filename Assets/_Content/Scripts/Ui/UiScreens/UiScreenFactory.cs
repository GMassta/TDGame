using _Content.Scripts.Ui.UiScreens.Modules;
using UnityEngine.UIElements;
using VContainer;

namespace _Content.Scripts.Ui.UiScreens
{
    public class UiScreenFactory
    {
        private readonly IObjectResolver _resolver;

        public UiScreenFactory(IObjectResolver resolver)
        {
            _resolver = resolver;
        }

        public T Create<T>() where T: IUiScreen
        {
            var uiScreen = _resolver.Resolve<T>();
            return uiScreen;
        }
    }
}