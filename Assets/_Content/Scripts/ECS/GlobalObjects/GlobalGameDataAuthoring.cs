using Unity.Entities;
using UnityEngine;

[DisallowMultipleComponent]
public class GlobalGameDataAuthoring : MonoBehaviour
{
    [SerializeField] private GameObject AddGoldVfxPrefab;
    private class GoldBagAuthoringBaker : Baker<GlobalGameDataAuthoring>
    {
        public override void Bake(GlobalGameDataAuthoring authoring)
        {
            var entity = GetEntity(TransformUsageFlags.None);
            
            AddComponent<Gold>(entity);
        }
    }
}

public struct Gold : IComponentData
{
    public int Value;
}