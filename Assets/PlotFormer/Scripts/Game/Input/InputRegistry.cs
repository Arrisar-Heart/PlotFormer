using System;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

namespace PlotFormer.Game.Input
{
    public static class InputRegistry
    {
        private static readonly Dictionary<Type, IInputActionCollection> Inputs = new();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void AutoInitialize()
        {
            Application.quitting += DisposeAll;
        }

        public static T Get<T>() where T : IInputActionCollection, new()
        {
            var type = typeof(T);

            if (!Inputs.TryGetValue(type, out var input))
            {
                input = new T();
                Inputs[type] = input;
                input.Enable();
            }

            return (T)input;
        }

        private static void DisposeAll()
        {
            foreach (var input in Inputs.Values)
            {
                input?.Disable();
                (input as IDisposable)?.Dispose();
            }
            Inputs.Clear();
        }
    }
}