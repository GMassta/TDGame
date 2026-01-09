using Unity.Entities;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace _Content.Scripts.ECS.GlobalObjects
{
    public partial class TowerRadiusSystem : SystemBase
    {
        protected override void OnCreate()
        {
            RequireForUpdate<TowerRadius>();
        }
        

        protected override void OnUpdate()
        {
            foreach (var (radius, entity) in SystemAPI.Query<RefRW<TowerRadius>>().WithEntityAccess())
            {
                if (Mathf.Approximately(radius.ValueRO.OldRadius, radius.ValueRO.Radius)) continue;
                var setRadius = radius.ValueRO.Radius * 2;

                var decal = EntityManager.GetComponentObject<DecalProjector>(entity);
                decal.size = new Vector3(setRadius, setRadius, 10);

                radius.ValueRW.OldRadius = radius.ValueRO.Radius;
            }
        }
    }
}