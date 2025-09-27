using System;
using UnityEngine;

namespace PlotFormer.Game.Core.Mechanics.Movement
{
    [Serializable]
    public class GroundMovementController : MovementControllerBase
    {
        [Space]
        [SerializeField] protected float jumpForce = 9.5f;

        [SerializeField] protected LayerMask groundLayer;

        [SerializeField] protected float groundCheckDistance = 0.1f;

        public virtual void Jump()
        {
            if (!IsGrounded()) return;

            OwnerRigidbody.linearVelocityY = jumpForce;
        }

        public virtual void JumpCancel()
        {
            if (IsGrounded() || OwnerRigidbody.linearVelocityY < 0) return;

            OwnerRigidbody.linearVelocityY /= 1.5f;
        }

        public virtual bool IsGrounded()
        {
            var boxSize = new Vector2(
                OwnerCollider.bounds.size.x * 0.9f,
                groundCheckDistance);

            var boxCenter = new Vector2(
                OwnerCollider.bounds.center.x,
                OwnerCollider.bounds.min.y - groundCheckDistance * 0.5f);

            return Physics2D.OverlapBox(boxCenter, boxSize, 0f, groundLayer);
        }
    }
}