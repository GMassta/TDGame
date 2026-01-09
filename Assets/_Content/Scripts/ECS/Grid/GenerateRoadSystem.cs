using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Transforms;

namespace _Content.Scripts.Grid
{
    public partial struct GenerateRoadSystem : ISystem
    {
        [BurstCompile]
        public void OnCreate(ref SystemState state)
        {
            state.RequireForUpdate<CreateWaypoints>();
        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            var ecb = new EntityCommandBuffer(Allocator.Temp);
            
            foreach (var (create, entity) in SystemAPI.Query<RefRO<CreateWaypoints>>().WithEntityAccess())
            {
                var roadsQuery = SystemAPI.QueryBuilder().WithAll<GridRoadSegment>().Build();
                var roadsEntities = roadsQuery.ToEntityArray(Allocator.Temp);
                var gridCells = SystemAPI.QueryBuilder().WithAll<GridCell>().Build();
                var cells = gridCells.ToComponentDataArray<GridCell>(Allocator.Temp);

                foreach (var road in roadsEntities)
                {
                    var roadBuffer = SystemAPI.GetBuffer<GridRoadSegment>(road);
                    var newRoad = ecb.AddBuffer<WaypointData>(road);
                    
                    foreach (var segment in roadBuffer)
                    {
                        foreach (var cell in cells)
                        {
                            if (cell.Coords.Equals(segment.Coords))
                            {
                                var grid = SystemAPI.GetComponent<GridSettings>(cell.Grid);
                                var viewTransform = SystemAPI.GetComponent<LocalTransform>(cell.View);
                                newRoad.Add(new WaypointData { Point = viewTransform.Position + grid.GridOffset });
                                break;
                            }
                        }
                    }
                }
            
                ecb.RemoveComponent<CreateWaypoints>(entity);
            }
            
            
            ecb.Playback(state.EntityManager);
            ecb.Dispose();
        }

        [BurstCompile]
        public void OnDestroy(ref SystemState state)
        {

        }
    }
}