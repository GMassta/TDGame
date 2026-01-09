using System;
using _Content.Scripts.Events;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace _Content.Scripts.ECS.Level
{
    public class LevelLoaderAuthoring: MonoBehaviour
    {
        [SerializeField] private AssetReference level;
        class Baker: Baker<LevelLoaderAuthoring>
        {
            public override void Bake(LevelLoaderAuthoring authoring)
            {
                var entity = CreateAdditionalEntity(TransformUsageFlags.None);
                AddComponent(entity, new LevelLoader
                {
                    JsonKey = authoring.level.AssetGUID,
                });
            }
        }
    }

    [Serializable]
    public struct RoadSegment
    {
        public int X;
        public int Y;
    }

    [Serializable]
    public struct Road
    {
        public RoadSegment[] Segments;
    }

    [Serializable]
    public struct Event
    {
        public EEventType Type;
        public EEventAction Action;
        public bool Once;
        
        public string[] Args;
    }

    [Serializable]
    public struct TileData
    {
        public int X;
        public int Y;
        public ETileType Type;
        public int Rotation;
        public int View;
    }

    [Serializable]
    public struct LevelData
    {
        public int GridSize;
        public Road[] Roads;
        public TileData[] Tiles;
        
        public int StartMoney;
        public Event[] Events;
    }

    public struct LevelLoader : IComponentData
    {
        public FixedString128Bytes JsonKey;
        public bool isLoaded;
    }
}