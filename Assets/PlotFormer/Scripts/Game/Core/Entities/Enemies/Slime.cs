using UnityEngine;
using PlotFormer.Game.Misc;
using PlotFormer.Game.Interfaces;
using PlotFormer.Game.ServiceLocator;
using PlotFormer.Game.Core.Entities.Player;
using PlotFormer.Game.Core.Mechanics.Attack;
using PlotFormer.Game.Core.Mechanics.Health;
using PlotFormer.Game.Core.Mechanics.Movement;

namespace PlotFormer.Game.Core.Entities.Enemies
{
    [RequireComponent(typeof(SpriteRenderer), typeof(Collider2D), typeof(Rigidbody2D))]
    public class Slime : EnemyBase, IDamageable
    {
        [SerializeField] private float detectDistance = 8.5f;

        [SerializeField] private HealthControllerBase healthController = new();
        [SerializeField] private SlimeMovementController movementController = new();
        [SerializeField] private DistantAttackController attackController = new();

        private SpriteFlicker _flicker;

        private SpriteRenderer _renderer;
        private Collider2D _collider;
        private Rigidbody2D _rigidbody2D;

        private void Awake()
        {
            _renderer = GetComponent<SpriteRenderer>();
            _collider = GetComponent<Collider2D>();
            _rigidbody2D = GetComponent<Rigidbody2D>();

            healthController.Init();
            movementController.Init(gameObject, _collider, _rigidbody2D);
            attackController.Init(gameObject);

            _flicker = new SpriteFlicker(_renderer);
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

        public void DoDamage(int amount)
        {
            healthController.RemoveHealth(amount);

            _flicker.StartFlicker(new Color(0.8f, 0.1f, 0.1f, 0.8f), 1f, 0.2f);

            if (!healthController.IsAlive())
            {
                if (ServiceRegistry.Current.TryGet<GameManager>(out var gameManager))
                {
                    gameManager.OnEnemyDeath();
                }
                Destroy(gameObject);
            }
        }
    }
}