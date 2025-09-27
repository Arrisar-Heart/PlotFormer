using UnityEngine;
using PlotFormer.Game.Core.Managers;

namespace PlotFormer.Game.ServiceLocator.Loaders
{
    public class ServiceLoader_Main : MonoBehaviour
    {
        [SerializeField] private GameManager gameManager;

        private void Awake()
        {
            ServiceRegistry.Initialize();

            ServiceRegistry.Current.Register(gameManager);
        }
    }
}