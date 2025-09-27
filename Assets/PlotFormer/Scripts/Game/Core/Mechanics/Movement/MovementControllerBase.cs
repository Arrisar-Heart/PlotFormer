using UnityEngine;

namespace PlotFormer.Game.Core.Mechanics.Movement
{
    [RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
    public abstract class MovementControllerBase : MonoBehaviour
    {
        [SerializeField] protected bool isFlippable = true;

        protected Rigidbody2D Rigidbody;
        protected Collider2D Collider;

        public float XDirection => Mathf.Sign(transform.localScale.x);

        protected virtual void Awake()
        {
            Rigidbody = GetComponent<Rigidbody2D>();
            Collider = GetComponent<Collider2D>();
        }

        protected virtual void TryToFlip(float newXDirection)
        {
            if (isFlippable &&
                !Mathf.Approximately(newXDirection, 0) &&
                !Mathf.Approximately(Mathf.Sign(newXDirection), Mathf.Sign(XDirection)))
            {
                Flip();
            }
        }

        protected virtual void Flip()
        {
            var scale = transform.localScale;
            scale.x *= -1;
            transform.localScale = scale;
        }

        public abstract void Move(Vector2 direction);

        public abstract void MoveTo(Vector2 location);
    }
}