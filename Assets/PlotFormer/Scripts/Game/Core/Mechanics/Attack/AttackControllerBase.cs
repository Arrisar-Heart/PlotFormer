using System;
using UnityEngine;
using PlotFormer.Game.Interfaces;

namespace PlotFormer.Game.Core.Mechanics.Attack
{
    [Serializable]
    public class AttackControllerBase
    {
        [Space]
        [SerializeField] protected float damage = 1f;

        [SerializeField] protected float attackCooldown = 1f;

        protected float LastAttackTime;

        public virtual bool CanAttack => Time.time >= LastAttackTime + attackCooldown;

        public virtual void Attack() => OnAttack();

        public virtual void Attack<T>(T target) where T : IDamageable
        {
            target.DoDamage(damage);

            OnAttack();
        }

        protected virtual void OnAttack() => LastAttackTime = Time.time;
    }
}