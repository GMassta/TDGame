using Unity.Entities;
using UnityEngine;

[DisallowMultipleComponent]
public class TowerRadiusAuthoring : MonoBehaviour
{
    private class TowerRadiusAuthoringBaker : Baker<TowerRadiusAuthoring>
    {
        public override void Bake(TowerRadiusAuthoring authoring)
        {
            var entity = GetEntity(TransformUsageFlags.Dynamic);
            AddComponent(entity, new TowerRadius());
        }
    }
}

public struct TowerRadius : IComponentData
{
    public float OldRadius;
    public float Radius;
}