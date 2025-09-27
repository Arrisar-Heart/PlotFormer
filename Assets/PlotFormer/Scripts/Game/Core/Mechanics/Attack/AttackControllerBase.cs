using UnityEngine;
using PlotFormer.Game.Interfaces;

namespace PlotFormer.Game.Core.Mechanics.Attack
{
    public abstract class AttackControllerBase : MonoBehaviour
    {
        [SerializeField] protected float attackCooldown = 1f;

        protected float LastAttackTime;

        public virtual bool CanAttack => Time.time >= LastAttackTime + attackCooldown;

        public abstract void Attack<T>(T target) where T : MonoBehaviour, IDamageable;

        protected virtual void OnAttack() => LastAttackTime = Time.time;
    }
}