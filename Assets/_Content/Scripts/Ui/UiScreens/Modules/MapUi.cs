using System.Linq;
using _Content.Scripts.Events;
using _Content.Scripts.Ui.CustomUi;
using Cysharp.Threading.Tasks;
using MessagePipe;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.UIElements;
using VContainer;
using VContainer.Unity;

namespace _Content.Scripts.Ui.UiScreens.Modules
{
    public class MapUi: IUiModule
    {
        public string buttonPrefabRef = "Ui/MapButtons";
        
        private VisualElement _root;
        private VisualElement _map;
        private VisualElement _towerShop;

        private TowerButton[] _buildTowerBtns;

        private Camera camera;
        
        private Vector3 selectedCellPosition;

        [Inject] 
        private UiController controller;
        
        public void Init(VisualElement root)
        {
            camera = Camera.main;
            
            _root = root;
            _map = _root.Q<VisualElement>("Map");
            _towerShop = _root.Q<VisualElement>("Shop").Q<VisualElement>();
            _buildTowerBtns = _towerShop.Query<TowerButton>().Build().ToArray();
            
            Load().Forget();
            SetControl();
        }

        private async UniTask Load()
        {
            var buttonPrefab = await Addressables.LoadAssetAsync<VisualTreeAsset>(buttonPrefabRef);
            var template1 = buttonPrefab.Instantiate();
            var template2 = buttonPrefab.Instantiate();
            
            Tick().Forget();
        }
        
        private void SetControl()
        {
            _map.RegisterCallback<PointerDownEvent>(PressOnMap);
            _map.RegisterCallback<PointerUpEvent>(RestOnMap);
            _map.RegisterCallback<PointerOutEvent>(ExitOnMap);
            _map.RegisterCallback<PointerMoveEvent>(DragOnMap);
            controller.OnSelectCell += SelectCell;
            controller.OnDeselectCell += DeselectCell;

            foreach (var btn in _buildTowerBtns)
                btn.RegisterCallback<PointerDownEvent>(PressOnTower);
        }

        private void PressOnTower(PointerDownEvent evt)
        {
            var btn = (evt.currentTarget as TowerButton);
            if(btn.IsDisabled) return;
            
            controller.PressOnTower(Input.mousePosition, btn.TowerType, btn.Cost);
        } 

        private void DeselectCell()
        {
            _towerShop.RemoveFromClassList("show_window");
        }

        private void SelectCell(Vector3 position, ETileType type)
        {
            if (type == ETileType.Empty)
            {
                _towerShop.AddToClassList("show_window");
            }
            else
            {
                _towerShop.RemoveFromClassList("show_window");
            }
        }

        private void PressOnMap(PointerDownEvent evt) => 
            controller.PressOnMap(Input.mousePosition);
        
        private void DragOnMap(PointerMoveEvent evt) =>
            controller.DragOnMap(Input.mousePosition);
        
        private void RestOnMap(PointerUpEvent evt) =>
            controller.RestOnMap(Input.mousePosition);

        private void ExitOnMap(PointerOutEvent evt) =>
            controller.OutOfMap();

        public async UniTask Tick()
        {
            // while (true)
            // {
            //     var pos = camera.WorldToScreenPoint(cellButtonPosition1);
            //     var uiPos = RuntimePanelUtils.ScreenToPanel(_root.panel, pos);
            //     
            //     mapButton1.style.top = Screen.height - uiPos.y;
            //     mapButton1.style.left = uiPos.x;
            //
            //     await UniTask.Yield();
            // }
        }

        public void SetMoney(UiController.EMoneyCmd cmd, int value)
        {
            foreach (var btn in _buildTowerBtns)
                btn.Disable(!btn.CheckValue(value));
        }
    }
}