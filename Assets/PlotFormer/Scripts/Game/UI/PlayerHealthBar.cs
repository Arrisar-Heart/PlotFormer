using UnityEngine;
using PlotFormer.Game.Core;
using PlotFormer.Game.ServiceLocator;

namespace PlotFormer.Game.UI
{
    public class PlayerHealthBar : MonoBehaviour
    {
        [SerializeField] private GameObject[] hearts;

        private void Start()
        {
            if (ServiceRegistry.Current.TryGet<GameManager>(out var gameManager))
            {
                gameManager.OnPlayerHealthChanged += OnPlayerHealthChanged;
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