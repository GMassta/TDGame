using System;
using System.Collections.Generic;
using UnityEngine;

namespace _Content.Scripts.GameSignalBus
{
    public class SignalBus
    {
        private readonly Dictionary<Type, List<Delegate>> _handlers = new();

        public void Subscribe<TSignal>(Action<TSignal> handler) where TSignal : ISignal
        {
            var type = typeof(TSignal);
            if (!_handlers.ContainsKey(type))
                _handlers[type] = new List<Delegate>();
            
            _handlers[type].Add(handler);
        }

        public void UnSubscribe<TSignal>(Action<TSignal> handler) where TSignal : ISignal
        {
            var type = typeof(TSignal);
            if (_handlers.TryGetValue(type, out var list))
                list.Remove(handler);
        }

        public void Fire<TSignal>(TSignal signal) where TSignal : ISignal
        {
            var type = typeof(TSignal);
            if(_handlers.TryGetValue(type, out var list))
                foreach (var handle in list)
                    ((Action<TSignal>)handle)(signal);
        }
    }
}