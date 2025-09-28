using System;
using UnityEngine;

namespace PlotFormer.Game.Core.Mechanics.Movement
{
    [Serializable]
    public class MovementControllerBase
    {
        [Space]
        public bool isFlippable = true;

        public float moveSpeed = 3f;

        protected GameObject Owner;
        protected Collider2D OwnerCollider;
        protected Rigidbody2D OwnerRigidbody;

        public virtual void Init(GameObject owner, Collider2D collider, Rigidbody2D rigidbody)
        {
            Owner = owner;
            OwnerCollider = collider;
            OwnerRigidbody = rigidbody;
        }

        public Vector2 Forward
        {
            get
            {
                var transform = Owner.transform;
                return (Vector2)transform.right * Mathf.Sign(transform.localScale.x);
            }
        }

        protected virtual void TryToFlip(float newForwardX)
        {
            if (isFlippable &&
                !Mathf.Approximately(newForwardX, 0) &&
                !Mathf.Approximately(Mathf.Sign(newForwardX), Mathf.Sign(Forward.x)))
            {
                Flip();
            }
        }

        protected virtual void Flip()
        {
            var scale = Owner.transform.localScale;
            scale.x *= -1;
            Owner.transform.localScale = scale;
        }

        public virtual void Move(Vector2 direction, bool flipIfPossible = true)
        {
            OwnerRigidbody.linearVelocityX = direction.x * moveSpeed;

            if (flipIfPossible) TryToFlip(direction.x);
        }

        public virtual void MoveTo(Vector2 location, bool flipIfPossible = true)
        {
            Move((location - (Vector2)Owner.transform.position).normalized, flipIfPossible);
        }
    }
}