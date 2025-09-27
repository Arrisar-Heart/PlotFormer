using UnityEngine;
using PlotFormer.Game.Interfaces;
using PlotFormer.Game.ServiceLocator;
using PlotFormer.Game.Core.Entities.Player;
using PlotFormer.Game.Core.Mechanics.Attack;
using PlotFormer.Game.Core.Mechanics.Movement;

namespace PlotFormer.Game.Core.Entities.Enemies
{
    [RequireComponent(typeof(Collider2D), typeof(Rigidbody2D))]
    public class Slime : MonoBehaviour, IDamageable
    {
        [Space]
        [SerializeField] private float detectDistance = 8.5f;

        [SerializeField] private SlimeMovementController movementController = new();
        [SerializeField] private DistantAttackController attackController = new();

        private Collider2D _collider;
        private Rigidbody2D _rigidbody2D;

        private void Awake()
        {
            _collider = GetComponent<Collider2D>();
            _rigidbody2D = GetComponent<Rigidbody2D>();

            movementController.Init(gameObject, _collider, _rigidbody2D);
            attackController.Init(gameObject);
        }

        private void Update()
        {
            if (ServiceRegistry.Current.TryGet<PlayerController>(out var player))
            {
                var sqrDist = Vector3.SqrMagnitude(transform.position - player.transform.position);

                if (sqrDist < detectDistance * detectDistance)
                {
                    movementController.MoveTo(player.transform.position);
                }

                attackController.Attack(player);
            }
        }

        public void DoDamage(float value)
        {
            print($"Ouch {value}");
        }
    }
}