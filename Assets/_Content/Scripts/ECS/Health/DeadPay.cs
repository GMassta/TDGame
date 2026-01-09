using Unity.Burst;
using Unity.Entities;

[UpdateAfter(typeof(DamageSystem))]
[UpdateBefore(typeof(DeadSystem))]
public partial struct DeadPay : ISystem
{
    [BurstCompile]
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<GameData>();
        state.RequireForUpdate(SystemAPI.QueryBuilder().WithAll<Dead, EnemyMoney>().Build());
    }

    [BurstCompile]
    public void OnDestroy(ref SystemState state)
    {
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        ref var data = ref SystemAPI.GetSingletonRW<GameData>().ValueRW;

        foreach (var enemyMoney in SystemAPI.Query<EnemyMoney>().WithAll<Dead>())
        {
            data.Money += enemyMoney.Value;
        }
    }
}