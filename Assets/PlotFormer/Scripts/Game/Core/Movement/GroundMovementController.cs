using UnityEngine;

namespace PlotFormer.Game.Core.Movement
{
    public class GroundMovementController : MovementControllerBase
    {
        [Space]
        [SerializeField] protected float moveSpeed = 3.5f;

        [SerializeField] protected float jumpForce = 9.5f;

        [Space]
        [SerializeField] protected LayerMask groundLayer;

        [SerializeField] protected float groundCheckDistance = 0.1f;

        public override void Move(Vector2 direction)
        {
            Rigidbody.linearVelocityX = direction.x * moveSpeed;

            if (!Mathf.Approximately(direction.x, 0) &&
                !Mathf.Approximately(Mathf.Sign(direction.x), Mathf.Sign(XDirection)))
            {
                Flip();
            }
        }

        public virtual void Jump()
        {
            if (!IsGrounded()) return;

            Rigidbody.linearVelocityY = jumpForce;
        }

        public virtual void JumpCancel()
        {
            if (IsGrounded() || Rigidbody.linearVelocityY < 0) return;

            Rigidbody.linearVelocityY /= 1.5f;
        }

        public virtual bool IsGrounded()
        {
            var boxSize = new Vector2(
                Collider.bounds.size.x * 0.9f,
                groundCheckDistance);

            var boxCenter = new Vector2(
                Collider.bounds.center.x,
                Collider.bounds.min.y - groundCheckDistance * 0.5f);

            return Physics2D.OverlapBox(boxCenter, boxSize, 0f, groundLayer);
        }
    }
}