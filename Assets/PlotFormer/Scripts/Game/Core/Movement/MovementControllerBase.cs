using UnityEngine;

namespace PlotFormer.Game.Core.Movement
{
    [RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
    public abstract class MovementControllerBase : MonoBehaviour
    {
        [SerializeField] protected bool isFacingRight = true;

        protected Rigidbody2D Rigidbody;
        protected Collider2D Collider;

        public float XDirection => isFacingRight ? 1f : -1f;

        protected virtual void Awake()
        {
            Rigidbody = GetComponent<Rigidbody2D>();
            Collider = GetComponent<Collider2D>();
        }

        protected virtual void Flip()
        {
            isFacingRight = !isFacingRight;
            var scale = transform.localScale;
            scale.x *= -1;
            transform.localScale = scale;
        }

        public virtual void Move(Vector2 direction) { }
    }
}