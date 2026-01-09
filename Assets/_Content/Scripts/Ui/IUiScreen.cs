using Cysharp.Threading.Tasks;
using UnityEngine.UIElements;

namespace _Content.Scripts.Ui
{
    public interface IUiScreen
    {
        VisualElement UiView { get; }
        StyleSheet UiStyle { get; }
        public UniTask Init();
        void Dispose();
    }
}