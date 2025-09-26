using UnityEngine;
using PlotFormer.Game.Input;
using UnityEngine.InputSystem;
using PlotFormer.Game.Interfaces;
using PlotFormer.Game.Core.Movement;
using PlotFormer.Game.Input.Generated;

namespace PlotFormer.Game.Core.Player
{
    [RequireComponent(typeof(PlayerMovementController))]
    public class PlayerController : MonoBehaviour, IService
    {
        private MainInput _mainInput;

        private PlayerMovementController _movementController;

        private void Awake()
        {
            _mainInput = InputRegistry.Get<MainInput>();

            _movementController = GetComponent<PlayerMovementController>();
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
        }
    }
}