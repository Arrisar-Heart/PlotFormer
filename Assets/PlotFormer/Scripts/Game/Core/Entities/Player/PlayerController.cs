using System;
using UnityEngine;
using PlotFormer.Game.Input;
using UnityEngine.InputSystem;
using PlotFormer.Game.Interfaces;
using PlotFormer.Game.Input.Generated;
using PlotFormer.Game.Core.Mechanics.Attack;
using PlotFormer.Game.Core.Mechanics.Health;
using PlotFormer.Game.Core.Mechanics.Movement;

namespace PlotFormer.Game.Core.Entities.Player
{
    [RequireComponent(typeof(Collider2D), typeof(Rigidbody2D), typeof(PlayerAnimator))]
    public class PlayerController : MonoBehaviour, IDamageable, IService
    {
        public event Action<int, int> OnHealthChanged;
        public event Action OnDeath;

        [SerializeField] private HealthControllerBase healthController = new();
        [SerializeField] private PlayerMovementController movementController = new();
        [SerializeField] private PlayerAttackController attackController = new();

        private MainInput _mainInput;

        private Collider2D _collider;
        private Rigidbody2D _rigidbody2D;
        private PlayerAnimator _animator;

        private void Awake()
        {
            _mainInput = InputRegistry.Get<MainInput>();

            _collider = GetComponent<Collider2D>();
            _rigidbody2D = GetComponent<Rigidbody2D>();
            _animator = GetComponent<PlayerAnimator>();

            healthController.Init();
            movementController.Init(gameObject, _collider, _rigidbody2D, _animator);
            attackController.Init(gameObject, movementController, _animator);
        }

        private void Update()
        {
            var moveInput = _mainInput.Player.Move.ReadValue<Vector2>();
            movementController.Move(moveInput, !_animator.IsAttacking);
        }

        private void OnEnable()
        {
            _mainInput.Player.Jump.performed += OnJump;
            _mainInput.Player.Jump.canceled += OnJumpCanceled;

            _mainInput.Player.Dash.performed += OnDash;
            _mainInput.Player.Attack.performed += OnAttack;
        }

        private void OnDisable()
        {
            _mainInput.Player.Jump.performed -= OnJump;
            _mainInput.Player.Jump.canceled -= OnJumpCanceled;

            _mainInput.Player.Dash.performed -= OnDash;
            _mainInput.Player.Attack.performed -= OnAttack;
        }

        private void OnJump(InputAction.CallbackContext context)
        {
            movementController.Jump();
        }

        private void OnJumpCanceled(InputAction.CallbackContext context)
        {
            movementController.JumpCancel();
        }

        private void OnDash(InputAction.CallbackContext context)
        {
            movementController.Dash();
        }

        private void OnAttack(InputAction.CallbackContext context)
        {
            attackController.Attack();
        }

        public void DoDamage(int amount)
        {
            if (!healthController.IsAlive()) return;

            var oldHealth = healthController.CurrentHealth;

            healthController.RemoveHealth(amount);

            OnHealthChanged?.Invoke(oldHealth, healthController.CurrentHealth);

            if (!healthController.IsAlive())
            {
                OnDeath?.Invoke();
            }
        }
    }
}