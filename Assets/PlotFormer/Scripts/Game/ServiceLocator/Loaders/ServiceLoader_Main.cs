using UnityEngine;

namespace PlotFormer.Game.ServiceLocator.Loaders
{
    public class ServiceLoader_Main : MonoBehaviour
    {
        private void Awake()
        {
            ServiceRegistry.Initialize();
        }
    }
}