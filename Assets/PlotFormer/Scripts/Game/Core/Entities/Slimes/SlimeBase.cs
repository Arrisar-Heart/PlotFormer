using UnityEngine;
using PlotFormer.Game.Interfaces;
using PlotFormer.Game.ServiceLocator;
using PlotFormer.Game.Core.Entities.Player;
using PlotFormer.Game.Core.Mechanics.Attack;
using PlotFormer.Game.Core.Mechanics.Movement;

namespace PlotFormer.Game.Core.Entities.Slimes
{
    [RequireComponent(typeof(SlimeMovementController), typeof(DistantAttackController))]
    public class SlimeBase : MonoBehaviour, IDamageable
    {
        [SerializeField] protected float detectDistance = 8.5f;

        protected SlimeMovementController MovementController;
        protected DistantAttackController AttackController;

        protected virtual void Awake()
        {
            MovementController = GetComponent<SlimeMovementController>();
            AttackController = GetComponent<DistantAttackController>();
        }

        protected virtual void Update()
        {
            if (ServiceRegistry.Current.TryGet<PlayerController>(out var player))
            {
                var sqrDist = Vector3.SqrMagnitude(transform.position - player.transform.position);

                if (sqrDist < detectDistance * detectDistance)
                {
                    MovementController.JumpTo(player.transform.position);
                }

                AttackController.Attack(player);
            }
        }

        public virtual void DoDamage(float value)
        {
            Debug.Log($"Ouch {value}");
        }
    }
}