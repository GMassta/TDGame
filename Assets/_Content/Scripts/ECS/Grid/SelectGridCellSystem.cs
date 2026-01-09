using _Content.Scripts.Ui;
using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Input = UnityEngine.Input;
using Unity.Transforms;
using UnityEngine;
using VContainer;

public partial class SelectGridCellSystem : SystemBase
{
    [Inject]
    private UiController controller;
    
    protected override void OnCreate()
    {
        RequireForUpdate<GridSettings>();
        RequireForUpdate<GridCell>();
    }

    protected override void OnUpdate()
    {
        if(controller == null) return;
        if (!controller.IsClickedOnMap(out var clickedPosition)) return;
        
        var camera = MainCameraInstance.instance;
        var position = clickedPosition;

        var gridEntity = SystemAPI.GetSingletonEntity<GridSettings>();
        
        var gridTransform = SystemAPI.GetComponent<LocalTransform>(gridEntity);
        var grid = SystemAPI.GetComponent<GridSettings>(gridEntity);
        var selection = grid.SelectedViewEntity;
        
        var ray = camera.ScreenPointToRay(position);

        var checkPosition = GetPositionOnPlane(ray, gridTransform.Position + grid.GridOffset, gridTransform.Up());
        var ECBSingleton = SystemAPI.GetSingleton<EndSimulationEntityCommandBufferSystem.Singleton>();
        
        var px = checkPosition.x;
        var pz = checkPosition.z;
        var halfCellSize = grid.CellScale * .5f;
        var selectedTransform = SystemAPI.GetComponent<LocalTransform>(selection);
        var ecb = ECBSingleton.CreateCommandBuffer(EntityManager.WorldUnmanaged);

        var isFound = false;
        var selectedCellType = ETileType.Empty;
        var foundPosition = float3.zero;

        foreach (var (gridCell, transform, entity) in 
                 SystemAPI.Query<RefRO<GridCell>, RefRO<LocalTransform>>().WithEntityAccess())
        {
            var cx = transform.ValueRO.Position.x;
            var cz = transform.ValueRO.Position.z;

            if (px > cx - halfCellSize && px <= cx + halfCellSize && pz > cz - halfCellSize && pz <= cz + halfCellSize)
            {
                var pos = new float3(cx, grid.GridOffset.y, cz);
                selectedTransform.Position = pos;
                ecb.SetComponent(selection, selectedTransform);
                ecb.RemoveComponent<Disabled>(selection);

                isFound = true;
                foundPosition = pos;
                selectedCellType = gridCell.ValueRO.tileType;
                
                if(SystemAPI.HasComponent<HasTower>(entity))
                    ecb.AddComponent<HasTowerSelectedCell>(entity);
                else
                    ecb.AddComponent<SelectedCell>(entity);
            }
            else
            {
                if(SystemAPI.HasComponent<SelectedCell>(entity))
                    ecb.RemoveComponent<SelectedCell>(entity);
            }
        }

        if (!isFound)
        {
            ecb.AddComponent<Disabled>(selection);
            controller.DeselectCell();
        }
        else
        {
            controller.SelectCell(foundPosition, selectedCellType);
        }
    }

    private float3 GetPositionOnPlane(Ray ray, float3 inPoint, float3 inNormal)
    {
        var plane = new Plane(inNormal, inPoint);
        return plane.Raycast(ray, out var dist)
            ? ray.GetPoint(dist)
            : Vector3.positiveInfinity;
    }
}

[BurstCompile]
[WithAll(typeof(GridCell))]
public partial struct SelectCellJob : IJobEntity
{
    public EntityCommandBuffer ECB;
    public Entity SelectedObjectEntity;
    public LocalTransform SelectedTransform;
    
    public float3 CheckPosition;
    public float CellSize;
    public bool Found;
    
    private void Execute(Entity entity, in GridCell cell, ref LocalTransform transform)
    {
        if(Found) return;
        
        var px = CheckPosition.x;
        var pz = CheckPosition.z;
        var cx = transform.Position.x;
        var cz = transform.Position.z;

        if (px > cx - CellSize && px <= cx + CellSize && pz > cz - CellSize && pz <= cz + CellSize)
        {
            var pos = new float3(cx, transform.Position.y, cz);
            SelectedTransform.Position = pos;
            ECB.SetComponent(SelectedObjectEntity, SelectedTransform);
            ECB.RemoveComponent<Disabled>(SelectedObjectEntity);
            Found = true;
        }
    }
}