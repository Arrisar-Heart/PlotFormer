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

        public bool IsJumping { get; private set; }
        public bool IsFalling { get; private set; }

        public bool IsDashing { get; private set; }
        public bool IsAttacking { get; private set; }

        public string CurrentAnimation { get; private set; }

        private Animator _animator;

        private void Awake()
        {
            _animator = GetComponent<Animator>();

            CurrentAnimation = IDLE_ANIM;
        }

        public void UpdateState(bool isGrounded, Vector2 velocity, Vector2 moveInput)
        {
            if (IsDashing || IsAttacking) return;

            if (isGrounded)
            {
                IsJumping = false;
                IsFalling = false;

                PlayAnimation(!Mathf.Approximately(moveInput.x, 0f) ? RUN_ANIM : IDLE_ANIM);
            }
            else
            {
                if (velocity.y > 0.1f && !IsFalling)
                {
                    PlayAnimation(JUMP_ANIM);
                    IsJumping = true;
                }
                else if (velocity.y < -0.1f)
                {
                    if (IsJumping)
                    {
                        PlayAnimation(TO_FALL_ANIM);
                        IsJumping = false;
                    }
                    else
                    {
                        PlayAnimation(FALL_ANIM);
                    }
                    IsFalling = true;
                }
            }
        }

        public void Jump()
        {
            IsJumping = true;
            IsFalling = false;
        }

        public void Dash()
        {
            ForcePlay(DASH_ANIM);

            IsDashing = true;
        }

        public void OnDashEnd() => IsDashing = false;

        public void Attack()
        {
            ForcePlay(ATTACK_ANIM);

            IsAttacking = true;
        }

        public void OnAttackEnd() => IsAttacking = false;

        public void ForcePlay(string animName)
        {
            PlayAnimation(animName, true);
        }

        private void PlayAnimation(string animName, bool force = false)
        {
            if (CurrentAnimation == animName && !force) return;

            CurrentAnimation = animName;

            _animator.Play(animName);
        }
    }
}