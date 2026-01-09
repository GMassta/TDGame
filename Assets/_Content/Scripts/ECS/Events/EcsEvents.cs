using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;

namespace _Content.Scripts.Events
{
    public enum EEventType
    {
        Start
    }
    
    public enum EEventAction
    {
        ShowDialog
    }

    public struct EventComponent : IComponentData
    {
        public EEventType Type;
        public bool Once;
    }

    public struct EventActionShowDialog : IComponentData
    {
        public FixedString64Bytes DialogName;
        public float Delay;
    }

    public struct GameEventStart : IComponentData { }

    public struct MapEvents : IComponentData
    {
        public float3 clickPosition;
        public float3 lookDelta;

        public bool isClicked;
    }
}