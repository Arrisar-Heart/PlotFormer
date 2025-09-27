using UnityEngine;
using PlotFormer.Game.Sound;
using PlotFormer.Game.Interfaces;
using PlotFormer.Game.ServiceLocator;
using PlotFormer.Game.Core.Entities.Player;

namespace PlotFormer.Game.Core
{
    public class GameManager : MonoBehaviour, IService
    {
        [SerializeField] private PlayerController playerPrefab;
        [SerializeField] private GameObject playerSpawn;

        private void Start()
        {
            if (!ServiceRegistry.Current.TryGet<PlayerController>(out var player))
            {
                var spawnTransform = playerSpawn.transform;
                player = Instantiate(playerPrefab, spawnTransform.position, spawnTransform.rotation);

                ServiceRegistry.Current.Register(player);
            }

            if (ServiceRegistry.Current.TryGet<SoundManager>(out var soundManager))
            {
                soundManager.PlayMusic(SoundType.MainMusic);
            }
        }
    }
}