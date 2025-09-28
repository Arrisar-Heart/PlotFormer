using System;
using UnityEngine;
using PlotFormer.Game.Sound;
using Cysharp.Threading.Tasks;
using PlotFormer.Game.ServiceLocator;

namespace PlotFormer.Game.Core.Mechanics.Movement
{
    [Serializable]
    public class SlimeMovementController : GroundMovementController
    {
        [Space]
        public float jumpCooldown = 1f;

        protected bool CanJump = true;

        protected bool CanResetJump;

        protected bool IsJumpResetting;

        public override void MoveTo(Vector2 location, bool flipIfPossible = true)
        {
            if (!IsGrounded()) return;

            if (!CanJump)
            {
                if (!IsJumpResetting) TryResetJump().Forget();

                return;
            }

            var direction = location.x - Owner.transform.position.x;

            if (flipIfPossible) TryToFlip(direction);

            OwnerRigidbody.linearVelocityX = CalculateVelocity(location.x, Mathf.Abs(direction));

            Jump();

            if (ServiceRegistry.Current.TryGet<SoundManager>(out var soundManager))
            {
                soundManager.PlaySFxSound(SoundType.SlimeJump, Owner.transform.position);
            }

            CanJump = false;
            CanResetJump = false;

            TryResetJump().Forget();
        }

        protected virtual async UniTaskVoid TryResetJump()
        {
            IsJumpResetting = true;

            var ctx = Owner.GetCancellationTokenOnDestroy();

            if (!CanResetJump)
            {
                await UniTask.WaitForSeconds(0.2f, cancellationToken: ctx);

                CanResetJump = true;
                IsJumpResetting = false;
            }
            else
            {
                await UniTask.WaitForSeconds(jumpCooldown, cancellationToken: ctx);

                CanJump = true;
                IsJumpResetting = false;
            }
        }

        protected virtual float CalculateVelocity(float locationX, float distanceX)
        {
            var direction = Mathf.Sign(locationX - Owner.transform.position.x);

            var speedFactor = Mathf.Clamp(distanceX / 5f, 0.3f, 1f);

            return direction * (moveSpeed * speedFactor);
        }
    }
}