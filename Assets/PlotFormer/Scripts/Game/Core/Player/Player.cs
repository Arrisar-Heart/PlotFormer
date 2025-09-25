using UnityEngine;
using PlotFormer.Game.Input;
using UnityEngine.InputSystem;
using PlotFormer.Game.Interfaces;
using PlotFormer.Game.Input.Generated;

namespace PlotFormer.Game.Core.Player
{
    [RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
    public class Player : MonoBehaviour, IService
    {
        [SerializeField] private float moveSpeed = 2f;

        [SerializeField] private float jumpForce = 5f;

        [SerializeField] private LayerMask groundLayer;

        [SerializeField] private float groundCheckDistance = 0.1f;

        private bool _isFacingRight = true;

        private bool _isGrounded;

        private MainInput _mainInput;

        private Rigidbody2D _rigidbody;
        private Collider2D _collider;

        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody2D>();
            _collider = GetComponent<Collider2D>();

            _mainInput = InputRegistry.Get<MainInput>();
        }

        private void OnEnable()
        {
            _mainInput.Player.Jump.performed += OnJump;
        }

        private void OnDisable()
        {
            _mainInput.Player.Jump.performed -= OnJump;
        }

        private void Update()
        {
            CheckGrounded();
            HandleMovement();
        }

        private void HandleMovement()
        {
            var moveInput = _mainInput.Player.Move.ReadValue<Vector2>();

            _rigidbody.linearVelocity = new Vector2(moveInput.x * moveSpeed, _rigidbody.linearVelocity.y);

            if (moveInput.x > 0 && !_isFacingRight || moveInput.x < 0 && _isFacingRight)
            {
                Flip();
            }
        }

        private void OnJump(InputAction.CallbackContext context)
        {
            if (_isGrounded)
            {
                _rigidbody.linearVelocity = new Vector2(_rigidbody.linearVelocity.x, jumpForce);
            }
        }

        private void CheckGrounded()
        {
            var boxSize = new Vector2(_collider.bounds.size.x * 0.9f, groundCheckDistance);
            var boxCenter = new Vector2(_collider.bounds.center.x, _collider.bounds.min.y - groundCheckDistance * 0.5f);

            _isGrounded = Physics2D.OverlapBox(boxCenter, boxSize, 0f, groundLayer);
        }

        private void Flip()
        {
            _isFacingRight = !_isFacingRight;
            var scale = transform.localScale;
            scale.x *= -1;
            transform.localScale = scale;
        }
    }
}