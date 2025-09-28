using UnityEngine;
using PlotFormer.Game.Core;
using PlotFormer.Game.ServiceLocator;
using PlotFormer.Game.Core.Entities.Player;

namespace PlotFormer.Game.UI
{
    public class PlayerHealthBar : MonoBehaviour
    {
        [SerializeField] private GameObject[] hearts;

        private void Start()
        {
            if (ServiceRegistry.Current.TryGet<PlayerController>(out var player))
            {
                player.OnHealthChanged += OnPlayerHealthChanged;
            }
            else if (ServiceRegistry.Current.TryGet<GameManager>(out var gameManager))
            {
                gameManager.OnPlayerRegistered += OnPlayerRegistered;
            }
        }

        private void OnPlayerRegistered()
        {
            if (ServiceRegistry.Current.TryGet<PlayerController>(out var player))
            {
                player.OnHealthChanged += OnPlayerHealthChanged;
            }
        }

        private void OnPlayerHealthChanged(int before, int after)
        {
            for (var I = 0; I < hearts.Length; I++)
            {
                hearts[I].SetActive(I + 1 <= after);
            }
        }
    }
}