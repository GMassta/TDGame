using Unity.Entities;
using UnityEngine;

public class VFXPrefabsAuthoring : MonoBehaviour
{
    [SerializeField] private GameObject AddGoldVFXPrefab;
    private class VFXPrefabsAuthoringBaker : Baker<VFXPrefabsAuthoring>
    {
        public override void Bake(VFXPrefabsAuthoring authoring)
        {
            var goldVfx = CreateAdditionalEntity(TransformUsageFlags.None);
            AddComponent<AddGoldVFXTag>(goldVfx);
            AddComponent(goldVfx, new GOPrefab
            {
                Prefab = GetEntity(authoring.AddGoldVFXPrefab, TransformUsageFlags.Dynamic)
            });
        }
    }
}

public struct GOPrefab : IComponentData
{
    public Entity Prefab;
}

public struct AddGoldVFXTag : IComponentData { }