using System;
using UnityEngine;
using PlotFormer.Game.Sound;
using Cysharp.Threading.Tasks;
using PlotFormer.Game.ServiceLocator;
using PlotFormer.Game.Core.Entities.Player;

namespace PlotFormer.Game.Core.Mechanics.Movement
{
    [Serializable]
    public class PlayerMovementController : GroundMovementController
    {
        [Space]
        [SerializeField] protected float dashSpeed = 8f;

        [SerializeField] protected float dashDuration = 0.2f;

        [SerializeField] protected float dashCooldown = 1f;

        [SerializeField] protected float stepCooldown = 0.5f;

        protected bool IsDashing;
        protected bool CanDash = true;

        protected float LastStepTime;

        protected PlayerAnimator OwnerAnimator;

        public virtual void Init(GameObject owner, Collider2D collider, Rigidbody2D rigidbody, PlayerAnimator animator)
        {
            base.Init(owner, collider, rigidbody);

            OwnerAnimator = animator;

            LastStepTime = Time.time;
        }

        public override void Move(Vector2 direction)
        {
            if (IsDashing) return;

            base.Move(direction);

            OwnerAnimator?.UpdateState(IsGrounded(), OwnerRigidbody.linearVelocity, direction);

            if (Mathf.Abs(direction.x) > 0.5 && IsGrounded() && Time.time >= LastStepTime + stepCooldown)
            {
                if (ServiceRegistry.Current.TryGet<SoundManager>(out var soundManager))
                {
                    soundManager.PlaySFxSound(SoundType.PlayerMove);
                }
                LastStepTime = Time.time;
            }
        }

        public override void Jump()
        {
            if (!IsGrounded()) return;

            IsDashing = false;

            OwnerRigidbody.linearVelocityY = jumpForce;

            OwnerAnimator?.Jump();

            if (ServiceRegistry.Current.TryGet<SoundManager>(out var soundManager))
            {
                soundManager.PlaySFxSound(SoundType.PlayerJump);
            }
        }

        public virtual void Dash()
        {
            if (!CanDash) return;

            StartDash().Forget();

            OwnerAnimator?.Dash();

            if (ServiceRegistry.Current.TryGet<SoundManager>(out var soundManager))
            {
                soundManager.PlaySFxSound(SoundType.PlayerDash);
            }
        }

        protected virtual async UniTaskVoid StartDash()
        {
            CanDash = false;
            IsDashing = true;

            var gravityScale = OwnerRigidbody.gravityScale;

            OwnerRigidbody.gravityScale = 0;
            OwnerRigidbody.linearVelocity = new Vector2(XDirection * dashSpeed, 0);

            var ctx = Owner.GetCancellationTokenOnDestroy();

            await UniTask.WaitForSeconds(dashDuration, cancellationToken: ctx);

            IsDashing = false;

            OwnerRigidbody.gravityScale = gravityScale;

            await UniTask.WaitForSeconds(dashCooldown, cancellationToken: ctx);

            CanDash = true;
        }
    }
}