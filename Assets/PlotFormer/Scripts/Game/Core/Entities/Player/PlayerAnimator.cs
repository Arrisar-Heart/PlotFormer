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
            if (_isAttacking && IsAnimationPlaying(ATTACK_ANIM)) return;
            if (_isDashing && IsAnimationPlaying(DASH_ANIM)) return;

            if (_isDashing && !IsAnimationPlaying(DASH_ANIM)) _isDashing = false;
            if (_isAttacking && !IsAnimationPlaying(ATTACK_ANIM)) _isAttacking = false;

            if (isGrounded)
            {
                _isJumping = false;
                _isFalling = false;
            }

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

                var tryingToMove = !Mathf.Approximately(moveInput.x, 0f);
                PlayAnimation(tryingToMove ? RUN_ANIM : IDLE_ANIM);
            }
        }

        public void Dash()
        {
            _isDashing = true;
            ForcePlay(DASH_ANIM);
        }

        public void Attack()
        {
            _isAttacking = true;
            ForcePlay(ATTACK_ANIM);
        }

        public void ForcePlay(string animationName)
        {
            PlayAnimation(animationName, true);
        }

        public void Jump()
        {
            _isJumping = true;
            _isFalling = false;
        }

        private void PlayAnimation(string animationName, bool force = false)
        {
            if (_currentAnimation == animationName && !force) return;

            _currentAnimation = animationName;

            _animator.Play(animationName);
        }

        private bool IsAnimationPlaying(string animationName)
        {
            var stateInfo = _animator.GetCurrentAnimatorStateInfo(0);
            return stateInfo.IsName(animationName) && stateInfo.normalizedTime < 1f;
        }
    }
}