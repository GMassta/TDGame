using System;
using System.Linq;
using Unity.Entities;
using UnityEngine;

[DisallowMultipleComponent]
public class GridTilesPrefabsAuthoring : MonoBehaviour
{
    [Serializable]
    private struct TilePrefabSetting
    {
        public ETileType type;
        public GameObject[] prefabs;
    }

    [SerializeField] private TilePrefabSetting[] settings;

    private class GridTilesPrefabsAuthoringBaker : Baker<GridTilesPrefabsAuthoring>
    {
        public override void Bake(GridTilesPrefabsAuthoring authoring)
        {
            var entity = GetEntity(TransformUsageFlags.None);
            var prefabsBuffer = AddBuffer<GridTilePrefab>(entity);
            var offsetBuffer = AddBuffer<GridTileOffsets>(entity);

            var settings = authoring.settings.ToDictionary(x => (int)x.type);
            var enumElements = Enum.GetValues(typeof(ETileType));
            foreach (int enumIndex in enumElements)
            {
                var start = prefabsBuffer.Length;

                if (settings.TryGetValue(enumIndex, out var data))
                {
                    foreach (var prefab in data.prefabs)
                    {
                        prefabsBuffer.Add(new GridTilePrefab
                            { prefab = GetEntity(prefab, TransformUsageFlags.Renderable) });
                    }
                }

                var count = prefabsBuffer.Length - start;
                offsetBuffer.Add(new GridTileOffsets
                {
                    startPosition = start,
                    count = count
                });
            }
            AddComponent<GridTilesPrefabs>(entity);
        }
    }
}
    
public enum ETileType
{
    Empty,
    Castle,
    DarkGate,
    Forest,
    Mountain,
    RoadLine,
    RoadRotate,
}

public struct GridTilesPrefabs : IComponentData
{
}

public struct GridTilePrefab : IBufferElementData
{
    public Entity prefab;
}

public struct GridTileOffsets : IBufferElementData
{
    public int startPosition;
    public int count;
}