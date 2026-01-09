using Unity.Entities;
using UnityEngine;

public class TowerAuthoring : MonoBehaviour
{
    [SerializeField] private GameObject missileView;
    [SerializeField] private float attackRadius = 3;
    [SerializeField] private float fireMinDelay = 1;
    [SerializeField] private float fireMaxDelay = 2;
    [SerializeField] private float damageMin = 1;
    [SerializeField] private float damageMax = 1;
    
    private class TowerAuthoringBaker : Baker<TowerAuthoring>
    {
        public override void Bake(TowerAuthoring authoring)
        {
            var entity = GetEntity(TransformUsageFlags.Dynamic);
            AddComponent(entity, new Tower
            {
                AttackRadius = authoring.attackRadius
            });
            AddComponent(entity, new MissileData
            {
                ViewPrefab = GetEntity(authoring.missileView, TransformUsageFlags.Dynamic),
                HitMinDelay = authoring.fireMinDelay,
                HitMaxDelay = authoring.fireMaxDelay,
                DamageMin = authoring.damageMin,
                DamageMax = authoring.damageMax,
            });
        }
    }
}