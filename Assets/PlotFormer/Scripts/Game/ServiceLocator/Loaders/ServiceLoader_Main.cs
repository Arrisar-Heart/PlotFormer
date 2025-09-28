using UnityEngine;
using PlotFormer.Game.UI;
using PlotFormer.Game.Core;
using PlotFormer.Game.Sound;

namespace PlotFormer.Game.ServiceLocator.Loaders
{
    public class ServiceLoader_Main : MonoBehaviour
    {
        [SerializeField] private GameManager gameManager;
        [SerializeField] private SoundManager soundManager;
        [SerializeField] private UIManager uiManager;

        private void Awake()
        {
            ServiceRegistry.Initialize();

            ServiceRegistry.Current.Register(gameManager);
            ServiceRegistry.Current.Register(soundManager);
            ServiceRegistry.Current.Register(uiManager);
        }
    }
}