using UnityEngine;
using PlotFormer.Game.Interfaces;

namespace PlotFormer.Game.Core.Mechanics.Attack
{
    public class AttackControllerBase : MonoBehaviour
    {
        [SerializeField] protected float attackDistance = 0.5f;
        [SerializeField] protected float attackCooldown = 1f;

        protected float LastAttackTime;

        public virtual void Attack<T>(T target) where T : MonoBehaviour, IDamageable
        {
            if (Time.time < LastAttackTime + attackCooldown) return;

            var sqrDist = Vector3.SqrMagnitude(transform.position - target.transform.position);

            if (sqrDist < attackDistance * attackDistance)
            {
                LastAttackTime = Time.time;

                target.DoDamage(0);
            }
        }
    }
}