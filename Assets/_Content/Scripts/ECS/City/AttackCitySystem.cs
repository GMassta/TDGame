using Unity.Burst;
using Unity.Entities;

[UpdateAfter(typeof(MoveByWaypoint)), UpdateBefore(typeof(DeadSystem))]
public partial struct AttackCitySystem : ISystem
{
    [BurstCompile]
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<City>();
    }

    [BurstCompile]
    public void OnDestroy(ref SystemState state)
    {
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        var entity = SystemAPI.GetSingletonEntity<City>();
        ref var city = ref SystemAPI.GetComponentRW<City>(entity).ValueRW;
        var attacker = city.Attacker;
        
        if(attacker == Entity.Null) return;
        var enemy = SystemAPI.GetComponent<Enemy>(attacker);
        city.CurrentHealth -= enemy.Damage;

        if (city.CurrentHealth <= 0)
        {
            city.CurrentHealth = 0;
            state.EntityManager.CreateSingleton<GameOver>();
            
            state.EntityManager.RemoveComponent<City>(entity);
        }

        state.EntityManager.AddComponent<Dead>(attacker);
        city.Attacker = Entity.Null;
    }
}