using System;
using UnityEngine;
using PlotFormer.Game.Interfaces;
using System.Collections.Generic;

namespace PlotFormer.Game.ServiceLocator
{
    public class ServiceRegistry
    {
        private readonly Dictionary<Type, IService> _services = new();

        private ServiceRegistry() { }

        public static ServiceRegistry Current { get; private set; }

        public static void Initialize()
        {
            Current = new ServiceRegistry();
        }

        public bool TryGet<T>(out T service) where T : IService
        {
            var found = _services.TryGetValue(typeof(T), out var value);
            service = (T)value;
            return found;
        }

        public T Get<T>() where T : IService
        {
            if (!TryGet(out T service))
            {
                throw new InvalidOperationException($"The {typeof(T)} is not found with the {GetType().Name}.");
            }
            return service;
        }

        public bool TryRegister<T>(T service) where T : IService
        {
            return _services.TryAdd(typeof(T), service);
        }

        public void Register<T>(T service) where T : IService
        {
            if (!TryRegister(service))
            {
                Debug.LogError($"The {typeof(T)} cannot be added to the {GetType().Name}.");
            }
        }

        public bool TryUnregister<T>() where T : IService
        {
            return _services.Remove(typeof(T));
        }

        public void Unregister<T>() where T : IService
        {
            if (!TryUnregister<T>())
            {
                Debug.LogError($"The {typeof(T)} is not found with the {GetType().Name}.");
            }
        }
    }
}