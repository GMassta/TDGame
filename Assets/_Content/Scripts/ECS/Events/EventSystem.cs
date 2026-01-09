using System;
using System.Collections.Generic;
using MessagePipe;
using Unity.Entities;
using VContainer;

namespace _Content.Scripts.Events
{
    [UpdateInGroup(typeof(FixedStepSimulationSystemGroup), OrderFirst = true)]
    public partial class EventSystem : SystemBase
    {
        protected override void OnDestroy()
        { }

        protected override void OnUpdate()
        {
            if (!SystemAPI.HasSingleton<MapEvents>())
            {
                var mapEventsEntity = EntityManager.CreateEntity();
                EntityManager.AddComponent<MapEvents>(mapEventsEntity);
            }
            
            ref var mapEvents = ref SystemAPI.GetSingletonRW<MapEvents>().ValueRW;
            
        }
    }
}