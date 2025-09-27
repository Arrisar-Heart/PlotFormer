using UnityEngine;
using PlotFormer.Game.Interfaces;
using PlotFormer.Game.ServiceLocator;
using PlotFormer.Game.Core.Entities.Player;
using PlotFormer.Game.Core.Mechanics.Attack;
using PlotFormer.Game.Core.Mechanics.Movement;

namespace PlotFormer.Scripts.Game.Core.Entities.Slimes
{
    [RequireComponent(typeof(SlimeMovementController), typeof(DistantAttackController))]
    public class SlimeBase : MonoBehaviour, IDamageable
    {
        [SerializeField] private float detectDistance = 8.5f;

        private SlimeMovementController _movementController;
        private DistantAttackController _attackController;

        private void Awake()
        {
            _movementController = GetComponent<SlimeMovementController>();
            _attackController = GetComponent<DistantAttackController>();
        }

        private void Update()
        {
            if (ServiceRegistry.Current.TryGet<Player>(out var player))
            {
                var sqrDist = Vector3.SqrMagnitude(transform.position - player.transform.position);

                if (sqrDist < detectDistance * detectDistance)
                {
                    _movementController.JumpTo(player.transform.position);
                }

                _attackController.Attack(player);
            }
        }

        public void DoDamage(float value)
        {
            Debug.Log($"Ouch {value}");
        }
    }
}