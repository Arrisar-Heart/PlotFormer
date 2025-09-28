using System;
using UnityEngine;
using Unity.Cinemachine;
using PlotFormer.Game.Sound;
using PlotFormer.Game.Interfaces;
using UnityEngine.SceneManagement;
using PlotFormer.Game.ServiceLocator;
using PlotFormer.Game.Core.Entities.Player;

namespace PlotFormer.Game.Core
{
    public class GameManager : MonoBehaviour, IService
    {
        public event Action<int, int> OnPlayerHealthChanged;

        [SerializeField] private GameObject playerSpawn;
        [SerializeField] private PlayerController playerPrefab;
        [SerializeField] private CinemachineCamera followCamera;

        [SerializeField] private int enemiesToWin = 1;
        public int CurrentEnemies { get; private set; }

        private void Start()
        {
            if (!ServiceRegistry.Current.TryGet<PlayerController>(out var player))
            {
                var spawnTransform = playerSpawn.transform;
                player = Instantiate(playerPrefab, spawnTransform.position, spawnTransform.rotation);

                player.OnHealthChanged += OnPlayerHealthChanged;
                player.OnDeath += RestartGame;

                if (followCamera) followCamera.Target.TrackingTarget = player.transform;

                ServiceRegistry.Current.Register(player);
            }

            if (ServiceRegistry.Current.TryGet<SoundManager>(out var soundManager))
            {
                soundManager.PlayMusic(SoundType.MainMusic);
            }
        }

        public void OnEnemyDeath()
        {
            CurrentEnemies++;

            if (CurrentEnemies >= enemiesToWin) RestartGame();
        }

        private void RestartGame()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}