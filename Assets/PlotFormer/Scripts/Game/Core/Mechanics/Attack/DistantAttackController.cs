using System;
using UnityEngine;

namespace PlotFormer.Game.Core.Mechanics.Attack
{
    [Serializable]
    public class DistantAttackController : AttackControllerBase
    {
        [Space]
        [SerializeField] protected float attackDistance = 0.5f;

        protected GameObject Owner;

        public virtual void Init(GameObject owner)
        {
            Owner = owner;
        }

        public override void Attack<T>(T target)
        {
            if (!CanAttack || target is not MonoBehaviour monoTarget) return;

            var sqrDist = Vector3.SqrMagnitude(Owner.transform.position - monoTarget.transform.position);

            if (sqrDist < attackDistance * attackDistance)
            {
                target.DoDamage(damage);

                OnAttack();
            }
        }
    }
}