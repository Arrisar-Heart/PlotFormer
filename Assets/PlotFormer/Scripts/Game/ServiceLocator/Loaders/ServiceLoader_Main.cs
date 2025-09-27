using UnityEngine;
using PlotFormer.Game.Core;
using PlotFormer.Game.Sound;

namespace PlotFormer.Game.ServiceLocator.Loaders
{
    public class ServiceLoader_Main : MonoBehaviour
    {
        [SerializeField] private GameManager gameManager;
        [SerializeField] private SoundManager soundManager;

        private void Awake()
        {
            ServiceRegistry.Initialize();

            ServiceRegistry.Current.Register(gameManager);
            ServiceRegistry.Current.Register(soundManager);
        }
    }
}