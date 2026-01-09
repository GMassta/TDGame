using System;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UIElements;

namespace _Content.Scripts.Ui
{
    public class ScopeActivator: MonoBehaviour
    {
        [SerializeField] private GameObject scope;
        private UIDocument document;

        private void Awake()
        {
            document = GetComponent<UIDocument>();
            RootAwaiter().Forget();
        }

        private async UniTask RootAwaiter()
        {
            await UniTask.WaitWhile(() => document.rootVisualElement == null);
            scope.SetActive(true);
            
            Destroy(this);
        }
    }
}