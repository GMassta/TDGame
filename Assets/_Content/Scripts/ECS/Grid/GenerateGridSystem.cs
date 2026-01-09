using System.Linq;
using _Content.Scripts.ECS.Level;
using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Rendering;
using Unity.Transforms;
using UnityEditor.Localization.Plugins.XLIFF.V20;
using UnityEngine;

namespace _Content.Scripts.Grid
{
    public partial struct GenerateGridSystem : ISystem
    {
        [BurstCompile]
        public void OnCreate(ref SystemState state)
        {
            state.RequireForUpdate<GridTilesPrefabs>();
            state.RequireForUpdate(SystemAPI
                .QueryBuilder()
                .WithAll<GridSettings, CreateGrid>()
                .Build());
        }
        
        [BurstCompile]
        public void OnDestroy(ref SystemState state)
        {

        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            var ecb = new EntityCommandBuffer(Allocator.Temp);
            var prefabsEntity = SystemAPI.GetSingletonEntity<GridTilesPrefabs>();
            var prefabs = SystemAPI.GetBuffer<GridTilePrefab>(prefabsEntity);
            var prefabsOffset = SystemAPI.GetBuffer<GridTileOffsets>(prefabsEntity);
            
            foreach (var (grid, transform, entity) in 
                     SystemAPI.Query<RefRW<GridSettings>, RefRO<LocalTransform>>()
                    .WithAll<CreateGrid>()
                    .WithEntityAccess())
            {
                var prefabBounds = SystemAPI.GetComponent<RenderBounds>(grid.ValueRO.CellView);
                var buffer = SystemAPI.GetBuffer<GridTile>(entity);
                grid.ValueRW.CellScale = prefabBounds.Value.Size.x;

                var markerEntity = grid.ValueRO.SelectedViewEntity;
                var cellPrefab = grid.ValueRO.CellView;
                var cellSize = grid.ValueRO.CellScale;
                var cellsCount = grid.ValueRO.GridXYCount;
                var gridSize = cellsCount * cellSize;

                var startPosition = transform.ValueRO.Position - new float3(gridSize * .5f, 0f, gridSize * .5f);

                for (var y = 0; y < grid.ValueRO.GridXYCount; y++)
                {
                    for (var x = 0; x < grid.ValueRO.GridXYCount; x++)
                    {
                        var position = new float3(cellSize * (x + .5f), 0, cellSize * (y + .5f));

                        var cellEntity = ecb.Instantiate(cellPrefab);
                        var coords = new int2(x, y);
                        ecb.SetComponent(cellEntity, LocalTransform.FromPositionRotation(
                                startPosition + position, quaternion.identity));

                        var view = Entity.Null;
                        var tileType = ETileType.Empty;

                        if (TryGetTile(buffer, coords, out var tile))
                        {
                            tileType = tile.CellType;
                            var tileIndex = tile.ViewIndex;
                            
                            var offset = prefabsOffset[(int)tileType];
                            if (offset.count <= 0 || offset.count < tileIndex)
                            {
                                view = ecb.CreateEntity();
                            }
                            else
                            {
                                var prefab = prefabs[offset.startPosition + tileIndex];
                                view = ecb.Instantiate(prefab.prefab);
                            }
                            
                            ecb.AddComponent(view, LocalTransform.FromPositionRotation(
                                startPosition + position, quaternion.RotateY(math.radians(tile.Rotation))));
                        }

                        ecb.AddComponent(cellEntity, new GridCell
                        {
                            tileType = tileType,
                            Coords = coords, 
                            Grid = entity, 
                            View = view, 
                        });
                    }
                }
                
                ecb.AddComponent<Disabled>(markerEntity);

                ecb.RemoveComponent<CreateGrid>(entity);
                ecb.AddComponent<CreateWaypoints>(entity);
            }
            
            ecb.Playback(state.EntityManager);
            ecb.Dispose();
        }

        private bool HasRoad(DynamicBuffer<GridRoadSegment> buffer, int2 coords)
        {
            foreach (var element in buffer)
            {
                if(element.Coords.x != coords.x || element.Coords.y != coords.y) continue;
                return true;
            }

            return false;
        }

        private bool TryGetTile(DynamicBuffer<GridTile> buffer, int2 coords, out GridTile tile)
        {
            foreach (var element in buffer)
            {
                if(element.Coords.x != coords.x || element.Coords.y != coords.y) continue;
                tile = element;
                return true;
            }

            tile = default;
            return false;
        }
    }
}