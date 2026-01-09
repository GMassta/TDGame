using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;


public partial struct WaypointGenerator : ISystem
{
    [BurstCompile]
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate(SystemAPI.QueryBuilder().WithAll<GridSettings>().WithNone<CreateGrid>().Build());
    }
    
    [BurstCompile]
    public void OnDestroy(ref SystemState state)
    {

    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        var gridEntity = SystemAPI.GetSingletonEntity<GridSettings>();
        ref var gridSettings = ref SystemAPI.GetComponentRW<GridSettings>(gridEntity).ValueRW;
        
        
    }
    
    private partial struct SearchWaypointsJob: IJobEntity
    {
        struct Frame
        {
            public int Index;
            public int Dir;
        }

        private static readonly int2[] Dirs =
        {
            new int2(0, 1),
            new int2(1, 0),
            new int2(0, -1),
            new int2(-1, 0),
        };

        static long PackKey(int2 coords) => ((long)coords.x << 32) | (uint)coords.y;
        public void Execute(Entity entity, [EntityIndexInQuery] int index, DynamicBuffer<GridTile> cells)
        {
            var posToIndex = new NativeHashMap<long, int>(cells.Length, Allocator.Temp);
            var starts = new NativeList<int>(Allocator.Temp);

            for (var i = 0; i < cells.Length; i++)
            {
                var cell = cells[i];
                
                posToIndex.Add(PackKey(cell.Coords), i);
                if(cell.CellType == ETileType.DarkGate) 
                    starts.Add(i);
            }

            var visited = new NativeList<int>(Allocator.Temp);
            var stack = new NativeList<Frame>(Allocator.Temp);

            for (var s = 0; s < starts.Length; s++)
            {
                var startIndex = starts[s];
                stack.Add(new Frame { Index = startIndex, Dir = 0 });

                while (stack.Length > 0)
                {
                    
                }
            }

            posToIndex.Dispose();
            starts.Dispose();
            visited.Dispose();
            stack.Dispose();
        }
    }
}