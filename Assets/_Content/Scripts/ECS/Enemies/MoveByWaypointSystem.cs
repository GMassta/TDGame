using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using UnityEngine;
using Random = Unity.Mathematics.Random;

namespace _Content.Scripts.ECS.Enemies
{
    public partial struct MoveByWaypointSystem : ISystem
    {
        private static Random rnd;
        [BurstCompile]
        public void OnCreate(ref SystemState state)
        {
            rnd = new Random(99324);
        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            var delta = SystemAPI.Time.DeltaTime;
            var ecb = new EntityCommandBuffer(Allocator.Temp);
            
            foreach (var (move, transform, walked, entity) in 
                     SystemAPI.Query<RefRW<MoveByWaypoint>, RefRW<LocalTransform>, RefRW<WalkingDistance>>().WithEntityAccess())
            {
                if(move.ValueRO.Waypoint == Entity.Null) continue;
                
                var waypoints = SystemAPI.GetBuffer<WaypointData>(move.ValueRO.Waypoint);
                var nextPoint = waypoints[move.ValueRO.NextPoint];

                var lastPoint = math.distance(waypoints[^1].Point, nextPoint.Point) <= .1f;
                var target = nextPoint.Point + move.ValueRO.NextPointNoise;

                var dist = math.distance(target, transform.ValueRO.Position);
                if (dist <= .1f)
                {
                    if (lastPoint)
                    {
                        if (SystemAPI.TryGetSingletonRW(out RefRW<City> city))
                        {
                            city.ValueRW.Attacker = entity;
                        }

                        ecb.RemoveComponent<MoveByWaypoint>(entity);
                        continue;
                    }

                    var maxNoise = move.ValueRO.MaxNoiseValue;
                    var half = maxNoise * .5f;

                    move.ValueRW.LastPoint = transform.ValueRO.Position;
                    
                    move.ValueRW.Elapsed = 0;
                    move.ValueRW.NextPoint++;
                    move.ValueRW.NextPointNoise = new float3(
                        rnd.NextFloat(maxNoise) - half, 
                        0, 
                        rnd.NextFloat(maxNoise) - half);
                    continue;
                }

                move.ValueRW.Elapsed += delta;
                var t = move.ValueRO.Elapsed / move.ValueRO.MoveTime;
                var dir = math.normalize(nextPoint.Point + move.ValueRO.NextPointNoise - move.ValueRO.LastPoint);
                transform.ValueRW.Position = math.lerp(move.ValueRO.LastPoint, nextPoint.Point + move.ValueRO.NextPointNoise, t);
                transform.ValueRW.Rotation = quaternion.LookRotationSafe(dir, math.up());

                walked.ValueRW.Value += move.ValueRO.MoveTime * delta;
            }
            
            ecb.Playback(state.EntityManager);
            ecb.Dispose();
        }

        [BurstCompile]
        public void OnDestroy(ref SystemState state)
        {

        }
    }
}