using _Content.Scripts.Events;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

namespace _Content.Scripts.ECS.Level
{
    public partial struct LevelLoadSystem: ISystem
    {
        public void OnCreate(ref SystemState state)
        {
            state.RequireForUpdate<LevelLoader>();
            state.RequireForUpdate<GridSettings>();
        }

        public void OnUpdate(ref SystemState state)
        {
            var ecb = new EntityCommandBuffer(Allocator.Temp);
            foreach (var (level, entity) in SystemAPI.Query<RefRO<LevelLoader>>().WithEntityAccess())
            {
                if (AddressableLoader.LoadAddressable(level.ValueRO.JsonKey.Value, out TextAsset result))
                {
                    var data = JsonUtility.FromJson<LevelData>(result.text);
                    var gridEntity = SystemAPI.GetSingletonEntity<GridSettings>();
                    ref var gridSettings = ref SystemAPI.GetComponentRW<GridSettings>(gridEntity).ValueRW;
                    var tileBuffer = ecb.AddBuffer<GridTile>(gridEntity);

                    gridSettings.GridXYCount = data.GridSize;
                    foreach (var tile in data.Tiles)
                    {
                        tileBuffer.Add(new GridTile
                        {
                            Coords = new int2(tile.X, tile.Y),
                            Rotation = tile.Rotation,
                            CellType = tile.Type,
                            ViewIndex = tile.View,
                        });
                    }

                    foreach (var road in data.Roads)
                    {
                        var roadBuff = ecb.AddBuffer<GridRoadSegment>(gridEntity);

                        foreach (var segment in road.Segments)
                            roadBuff.Add(new GridRoadSegment { Coords = new int2(segment.X, segment.Y)});
                    }

                    foreach (var dataEvent in data.Events)
                    {
                        var eventEntity = ecb.CreateEntity(); 
                        ecb.AddComponent(eventEntity, new EventComponent { Type = dataEvent.Type, Once = dataEvent.Once});
                        ecb.AddComponent(eventEntity, CreateEventAction(dataEvent.Action, dataEvent.Args));
                    }

                    var gameData = new GameData();
                    gameData.Money = data.StartMoney;

                    ecb.AddComponent(gridEntity, gameData);
                    ecb.AddComponent<CreateGrid>(gridEntity);
                    ecb.RemoveComponent<LevelLoader>(entity);
                }
            }
            
            ecb.Playback(state.EntityManager);
            ecb.Dispose();
        }

        private IComponentData CreateEventAction(EEventAction action, string[] args) => action switch
        {
            EEventAction.ShowDialog => new EventActionShowDialog {DialogName = args[0], Delay = float.Parse(args[1])}
        };
    }
}