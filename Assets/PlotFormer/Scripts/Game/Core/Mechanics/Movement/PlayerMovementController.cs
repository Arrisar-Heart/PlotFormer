using UnityEngine;
using Cysharp.Threading.Tasks;
using PlotFormer.Game.Core.Entities.Player;

namespace PlotFormer.Game.Core.Mechanics.Movement
{
    [RequireComponent(typeof(PlayerAnimator))]
    public class PlayerMovementController : GroundMovementController
    {
        [Space]
        [SerializeField] protected float dashSpeed = 8f;

        [SerializeField] protected float dashDuration = 0.2f;

        [SerializeField] protected float dashCooldown = 1f;

        protected bool IsDashing;
        protected bool CanDash = true;

        protected PlayerAnimator PlayerAnimator;

        protected override void Awake()
        {
            base.Awake();

            PlayerAnimator = GetComponent<PlayerAnimator>();
        }

        public override void Move(Vector2 direction)
        {
            if (IsDashing) return;

            base.Move(direction);

            PlayerAnimator.UpdateState(IsGrounded(), Rigidbody.linearVelocity, direction);
        }

        public override void Jump()
        {
            if (!IsGrounded()) return;

            IsDashing = false;

            Rigidbody.linearVelocityY = jumpForce;

            PlayerAnimator.Jump();
        }

        public virtual void Dash()
        {
            if (!CanDash) return;

            StartDash().Forget();

            PlayerAnimator.Dash();
        }

        protected virtual async UniTaskVoid StartDash()
        {
            CanDash = false;
            IsDashing = true;

            var gravityScale = Rigidbody.gravityScale;

            Rigidbody.gravityScale = 0;
            Rigidbody.linearVelocity = new Vector2(XDirection * dashSpeed, 0);

            var ctx = this.GetCancellationTokenOnDestroy();

            await UniTask.WaitForSeconds(dashDuration, cancellationToken: ctx);

            IsDashing = false;

            Rigidbody.gravityScale = gravityScale;

            await UniTask.WaitForSeconds(dashCooldown, cancellationToken: ctx);

            CanDash = true;
        }
    }
}