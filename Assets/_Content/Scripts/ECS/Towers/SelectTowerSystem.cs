using Unity.Collections;
using Unity.Entities;
using Unity.Transforms;
using UnityEngine;

namespace _Content.Scripts.ECS.Towers
{
    public partial class SelectTowerSystem : SystemBase
    {
        protected override void OnCreate()
        {
            RequireForUpdate<HasTowerSelectedCell>();
        }
        
        protected override void OnUpdate()
        {
            var radiusQuery = SystemAPI.QueryBuilder().WithAll<TowerRadius>()
                 .WithOptions(EntityQueryOptions.IncludeDisabledEntities).Build();
            var radiusEntities = radiusQuery.ToEntityArray(Allocator.Temp);
            var radiusEntity = radiusEntities[0];
            
            var selectedQuery = SystemAPI.QueryBuilder().WithAll<HasTowerSelectedCell, GridCell>().Build();
            var selectedEntities = selectedQuery.ToEntityArray(Allocator.Temp);
            if (selectedEntities.Length <= 0)
            {
                EntityManager.AddComponent<Disabled>(radiusEntity);
                return;
            }
            
            var selected = selectedEntities[0];
            var cell = SystemAPI.GetComponent<GridCell>(selected);
            var towerEntity = SystemAPI.GetComponent<HasTower>(selected).Tower;
            var tower = SystemAPI.GetComponent<Tower>(towerEntity);
            
            if (SystemAPI.HasComponent<Disabled>(radiusEntity))
            {
                EntityManager.RemoveComponent<Disabled>(radiusEntity);
            }
            
            ref var radius = ref SystemAPI.GetComponentRW<TowerRadius>(radiusEntity).ValueRW;
            ref var radiusTransform = ref SystemAPI.GetComponentRW<LocalTransform>(radiusEntity).ValueRW;
            var cellTransform = SystemAPI.GetComponent<LocalTransform>(cell.View);
            
            radius.Radius = tower.AttackRadius;
            radiusTransform.Position = cellTransform.Position;
        }
    }
}