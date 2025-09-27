using UnityEngine;
using PlotFormer.Game.ServiceLocator;
using PlotFormer.Game.Core.Entities.Player;
using PlotFormer.Game.Core.Mechanics.Movement;

namespace PlotFormer.Scripts.Game.Core.Entities.Slimes
{
    [RequireComponent(typeof(SlimeMovementController))]
    public class SlimeBase : MonoBehaviour
    {
        [SerializeField] private float detectionRadius = 8.5f;

        private SlimeMovementController _movementController;

        private void Awake()
        {
            _movementController = GetComponent<SlimeMovementController>();
        }

        private void Update()
        {
            if (ServiceRegistry.Current.TryGet<Player>(out var player))
            {
                var sqrDist = Vector3.SqrMagnitude(transform.position - player.transform.position);

                if (sqrDist < detectionRadius * detectionRadius)
                {
                    _movementController.JumpTo(player.transform.position);
                }
            }
        }
    }
}