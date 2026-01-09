using _Content.Scripts.Ui;
using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;
using VContainer;

public partial class CameraControlSystem : SystemBase
{
    [Inject]
    private UiController controller;
    
    [BurstCompile]
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate(SystemAPI.QueryBuilder().WithAll<OrbitCamera, OrbitCameraControl>().Build());
    }

    [BurstCompile]
    protected override void OnUpdate()
    {
        var delta = SystemAPI.Time.DeltaTime;
        foreach (var (camera, control) in 
                 SystemAPI.Query<RefRO<OrbitCamera>, RefRW<OrbitCameraControl>>())
        {
            if (controller.IsMapRotate(out var lookDelta))
            {
                control.ValueRW.lookDegreesDelta = new float2(lookDelta.x, lookDelta.y);
            }
            else
            {
                if (math.length(control.ValueRO.lookDegreesDelta) > 0)
                    control.ValueRW.lookDegreesDelta = math.lerp(control.ValueRO.lookDegreesDelta, Vector2.zero, 
                        camera.ValueRO.RotationDamp * delta);
            }
        }
    }
}