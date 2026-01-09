using System;
using UnityEngine;


namespace _Content.Scripts.Ui
{
    public class UiController
    {
        #region Enums

        public enum EMoneyCmd
        {
            Add, Remove, Set
        }

        #endregion
        
        #region UiToECSFields

        private int buildTower = -1;
        private int price = -1;

        private Vector3 clickPosition;
        private Vector3 lookDelta;
        
        private Vector3 lastLookPosition;
        private bool inStartingBuildTower;
        private bool isMapClicked;
        private bool inRotateMap;
        private bool isMapDrag;

        #endregion

        #region ECSToUiFields

        public Action<EMoneyCmd, int> OnSetMoney;
        public Action<Vector3, ETileType> OnSelectCell;
        public Action<bool> ShowGameOver;
        public Action OnDeselectCell;
        public Action CloseGameWindows;

        #endregion

        #region UiToECSMethods

        public void PressOnMap(Vector3 position)
        {
            inRotateMap = true;
            clickPosition = position;
        }
        
        public void PressOnTower(Vector3 position, int type, int cost)
        {
            inStartingBuildTower = true;
            clickPosition = position;
            buildTower = type;
            price = cost;
        }

        public void DragOnMap(Vector3 position)
        {
            if(!inRotateMap && !inStartingBuildTower) return;
            if(!isMapDrag && Vector3.Distance(clickPosition, position) < 10) return;
            if (!isMapDrag)
            {
                isMapDrag = true;
                lastLookPosition = position;
            }

            if (inRotateMap)
            {
                lookDelta = lastLookPosition - position;
                lastLookPosition = position;
            }
        }
        
        public void RestOnMap(Vector3 mousePosition)
        {
            inRotateMap = false;
            
            if (isMapDrag)
            {
                lastLookPosition = Vector3.zero;
                isMapDrag = false;

                if (inStartingBuildTower)
                {
                    buildTower = 0;
                } 
                else return;
            }

            clickPosition = mousePosition;
            inStartingBuildTower = false;
            isMapClicked = true;
        }

        public void OutOfMap()
        {
            inStartingBuildTower = false;
            inRotateMap = false;
            isMapDrag = false;
            lastLookPosition = Vector3.zero;
        }

        public bool IsClickedOnMap(out Vector3 position)
        {
            position = clickPosition;
            if (isMapDrag) return false;

            if (!isMapClicked) return false;
            isMapClicked = false;
            return true;
        }

        public bool IsMapRotate(out Vector3 delta)
        {
            delta = -lookDelta;
            lookDelta = Vector3.zero;
            return delta.magnitude > 0;
        }

        public bool IsBuildTower(out int towerIndex, out int cost)
        {
            towerIndex = buildTower;
            cost = price;
            buildTower = -1;
            price = -1;
            
            return towerIndex >= 0;
        }

        #endregion

        #region ECSToUiMethods

        public void SelectCell(Vector3 position, ETileType cellType) => OnSelectCell?.Invoke(position, cellType);
        public void DeselectCell() => OnDeselectCell?.Invoke();

        public void SetMoney(EMoneyCmd cmd, int value) => OnSetMoney?.Invoke(cmd, value);

        #endregion

    }
}