using _Content.Scripts.ECS.Level;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Serialization;

public class GridAuthoring : MonoBehaviour
{
    [SerializeField] private Vector3 gridOffset;
    [SerializeField] private int gridXYCount = 10;
    [Header("Selection")] 
    [SerializeField] private GameObject selectedView;
    [SerializeField] private GameObject cellView;
    
    private class GridAuthoringBaker : Baker<GridAuthoring>
    {
        public override void Bake(GridAuthoring authoring)
        {
            var entity = GetEntity(TransformUsageFlags.Dynamic);
            var settings = new GridSettings
            {
                GridOffset = authoring.gridOffset,
                GridXYCount = authoring.gridXYCount,
                
                SelectedViewEntity = GetEntity(authoring.selectedView, TransformUsageFlags.Dynamic),
                CellView = GetEntity(authoring.cellView, TransformUsageFlags.Dynamic),
            };
            
            AddComponent(entity, settings);
        }
    }
}

public struct CreateGrid : IComponentData
{
}

public struct SelectedCell : IComponentData
{
}

public struct HasTowerSelectedCell : IComponentData, IEnableableComponent
{
}

public struct GridSettings : IComponentData
{
    public float3 GridOffset;
    public int GridXYCount;
    public float CellScale;

    public Entity SelectedViewEntity;
    public Entity CellView;
}

public struct GridCell : IComponentData
{
    public Entity Grid;
    public Entity View;
    public int2 Coords;
    public ETileType tileType;
}

public struct GridTile : IBufferElementData
{
    public int2 Coords;
    public ETileType CellType;
    public int Rotation;
    public int ViewIndex;
}

public struct GridRoadSegment : IBufferElementData
{
    public int2 Coords;
}

