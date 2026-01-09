using Unity.Entities;
using UnityEngine;

[DisallowMultipleComponent]
public class CityAuthoring : MonoBehaviour
{
    [SerializeField] private float CityHealth;
    
    private class CityAuthoringBaker : Baker<CityAuthoring>
    {
        public override void Bake(CityAuthoring authoring)
        {
            var entity = GetEntity(TransformUsageFlags.None);
            AddComponent(entity, new City
            {
                MaxHealth = authoring.CityHealth,
                CurrentHealth = authoring.CityHealth,
            });
        }
    }
}
    
public struct City : IComponentData
{
    public float MaxHealth;
    public float CurrentHealth;

    public Entity Attacker;
}