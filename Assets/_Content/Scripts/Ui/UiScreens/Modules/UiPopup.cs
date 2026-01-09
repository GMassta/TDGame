using System;
using Cysharp.Threading.Tasks;
using UnityEngine.UIElements;
using VContainer;

namespace _Content.Scripts.Ui.UiScreens.Modules
{
    public class UiPopup: IUiModule
    {
        private VisualElement popupArea;
        private VisualElement background;
        private VisualElement gameOverWindow;
        private Button gameOverExitButton;
        
        [Inject] 
        private UiController controller;

        [Inject] 
        private GameManager gameManager;

        public void Init(VisualElement root)
        {
            popupArea = root;
            background = popupArea.Q<VisualElement>("Background");
            gameOverWindow = popupArea.Q<VisualElement>("GameOver");
            gameOverExitButton = gameOverWindow.Q<Button>("ExitButton");
            
            Show(false);

            controller.ShowGameOver += ShowGameOver;
            gameOverExitButton.RegisterCallback<ClickEvent>(ExitToMenu);
        }

        private void ExitToMenu(ClickEvent evt)
        {

            gameManager.OpenMenuUi().Forget();
        }

        private void ShowGameOver(bool show)
        {
            Show(show);
        }

        private void Show(bool show)
        {
            popupArea.style.display = (show) ? DisplayStyle.Flex : DisplayStyle.None;
        }
    }
}