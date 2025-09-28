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
        public float dashSpeed = 8f;

        public float dashDuration = 0.2f;

        public float dashCooldown = 1f;

        public float stepCooldown = 0.5f;

        protected bool CanDash = true;

        protected bool IsDashing;

        protected float LastStepTime;

        protected PlayerAnimator OwnerAnimator;

        public virtual void Init(GameObject owner, Collider2D collider, Rigidbody2D rigidbody, PlayerAnimator animator)
        {
            base.Init(owner, collider, rigidbody);

            OwnerAnimator = animator;

            LastStepTime = Time.time;
        }

        public override void Move(Vector2 direction, bool flipIfPossible = true)
        {
            if (IsDashing) return;

            base.Move(direction, flipIfPossible);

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