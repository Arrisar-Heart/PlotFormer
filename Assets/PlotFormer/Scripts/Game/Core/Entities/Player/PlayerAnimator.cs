using UnityEngine;

namespace PlotFormer.Game.Core.Entities.Player
{
    [RequireComponent(typeof(Animator))]
    public class PlayerAnimator : MonoBehaviour
    {
        public const string IDLE_ANIM = "Idle";
        public const string RUN_ANIM = "Run";
        public const string JUMP_ANIM = "Jump";
        public const string TO_FALL_ANIM = "ToFall";
        public const string FALL_ANIM = "Fall";
        public const string DASH_ANIM = "Dash";
        public const string ATTACK_ANIM = "Attack";

        private string _currentAnimation;

        private bool _isJumping;
        private bool _isFalling;

        private bool _isDashing;
        private bool _isAttacking;

        private Animator _animator;

        private void Awake()
        {
            _animator = GetComponent<Animator>();

            _currentAnimation = IDLE_ANIM;
        }

        public void UpdateState(bool isGrounded, Vector2 velocity, Vector2 moveInput)
        {
            if (_isDashing || _isAttacking) return;

            if (!isGrounded)
            {
                if (velocity.y > 0.1f && !_isFalling)
                {
                    PlayAnimation(JUMP_ANIM);
                    _isJumping = true;
                }
                else if (velocity.y < -0.1f)
                {
                    if (_isJumping)
                    {
                        PlayAnimation(TO_FALL_ANIM);
                        _isJumping = false;
                    }
                    else
                    {
                        PlayAnimation(FALL_ANIM);
                    }
                    _isFalling = true;
                }
            }
            else
            {
                _isJumping = false;
                _isFalling = false;

                PlayAnimation(!Mathf.Approximately(moveInput.x, 0f) ? RUN_ANIM : IDLE_ANIM);
            }
        }

        public void Jump()
        {
            _isJumping = true;
            _isFalling = false;
        }

        public void Dash()
        {
            ForcePlay(DASH_ANIM);

            _isDashing = true;
        }

        public void OnDashEnd() => _isDashing = false;

        public void Attack()
        {
            ForcePlay(ATTACK_ANIM);

            _isAttacking = true;
        }

        public void OnAttackEnd() => _isAttacking = false;

        public void ForcePlay(string animName)
        {
            PlayAnimation(animName, true);
        }

        private void PlayAnimation(string animName, bool force = false)
        {
            if (_currentAnimation == animName && !force) return;

            _currentAnimation = animName;

            _animator.Play(animName);
        }
    }
}