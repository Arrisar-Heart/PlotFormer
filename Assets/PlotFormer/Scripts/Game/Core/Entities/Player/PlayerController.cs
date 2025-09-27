using UnityEngine;
using PlotFormer.Game.Input;
using UnityEngine.InputSystem;
using PlotFormer.Game.Interfaces;
using PlotFormer.Game.Input.Generated;
using PlotFormer.Game.Core.Mechanics.Attack;
using PlotFormer.Game.Core.Mechanics.Movement;

namespace PlotFormer.Game.Core.Entities.Player
{
    [RequireComponent(typeof(PlayerMovementController), typeof(PlayerAttackController))]
    public class PlayerController : MonoBehaviour, IDamageable, IService
    {
        private MainInput _mainInput;

        private PlayerMovementController _movementController;
        private PlayerAttackController _attackController;

        private void Awake()
        {
            _mainInput = InputRegistry.Get<MainInput>();

            _movementController = GetComponent<PlayerMovementController>();
            _attackController = GetComponent<PlayerAttackController>();
        }

        private void Update()
        {
            _movementController.Move(_mainInput.Player.Move.ReadValue<Vector2>());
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
            _movementController.Jump();
        }

        private void OnJumpCanceled(InputAction.CallbackContext context)
        {
            _movementController.JumpCancel();
        }

        private void OnDash(InputAction.CallbackContext context)
        {
            _movementController.Dash();
        }

        private void OnAttack(InputAction.CallbackContext context)
        {
            _attackController.Attack();
        }

        public void DoDamage(float value)
        {
            Debug.Log($"Ouch {value}");
        }
    }
}