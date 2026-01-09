using _Content.Scripts.Ui;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using UnityEngine;
using VContainer;

[UpdateAfter(typeof(SelectGridCellSystem))]
public partial class BuildTowerSystem : SystemBase
{
    [Inject] private UiController controller;

    protected override void OnCreate()
    {
        RequireForUpdate<SelectedCell>();
    }

    protected override void OnUpdate()
    {
        var CanBuild = controller.IsBuildTower(out var index, out var cost);
        if(!CanBuild) return;
        
        var selectedQuery = SystemAPI.QueryBuilder().WithAll<SelectedCell, GridCell>().Build();
        var selectedEntities = selectedQuery.ToEntityArray(Allocator.Temp);
        if(selectedEntities.Length <= 0) return;
        
        var selected = selectedEntities[0];

        if(SystemAPI.HasComponent<HasTower>(selected)) return;
        var cell = SystemAPI.GetComponent<GridCell>(selected);
        if(cell.tileType != ETileType.Empty) return;

        var towerPrefabs = SystemAPI.GetSingletonBuffer<TowerPrefabs>();
        foreach (var tp in towerPrefabs)
        {
            if (tp.Type != (ETowerType)index) continue;

            var entity = EntityManager.Instantiate(tp.Prefab);
            var cellPosition = SystemAPI.GetComponent<LocalTransform>(cell.View).Position;
            var towerPosition = SystemAPI.GetComponent<LocalTransform>(entity);
            towerPosition.Position.x = cellPosition.x;
            towerPosition.Position.z = cellPosition.z;
            EntityManager.SetComponentData(entity, towerPosition);
            EntityManager.AddComponentData(selected, new HasTower { Tower = entity });

            controller.RestOnMap(new Vector3(1000, 1000, 1000));
            break;
        }

        ref var gameData = ref SystemAPI.GetSingletonRW<GameData>().ValueRW;
        gameData.Money -= cost;
    }
}