using UnityEngine;
using PlotFormer.Game.Core.Entities.Player;
using PlotFormer.Game.Core.Mechanics.Movement;

namespace PlotFormer.Scripts.Game.Core.Entities.Slimes
{
    [RequireComponent(typeof(SlimeMovementController))]
    public class SlimeBase : MonoBehaviour
    {
        private SlimeMovementController _movementController;

        private void Awake()
        {
            _movementController = GetComponent<SlimeMovementController>();
        }

        private void Update()
        {
            var player = FindAnyObjectByType<Player>();

            if (player) _movementController.JumpTo(player.transform.position);
        }
    }
}