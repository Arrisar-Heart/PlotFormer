using UnityEngine;

namespace PlotFormer.Game.Core.Mechanics.Attack
{
    public class DistantAttackController : AttackControllerBase
    {
        [Space]
        [SerializeField] protected float attackDistance = 0.5f;

        public override void Attack<T>(T target)
        {
            if (!CanAttack || target is not MonoBehaviour monoTarget) return;

            var sqrDist = Vector3.SqrMagnitude(transform.position - monoTarget.transform.position);

            if (sqrDist < attackDistance * attackDistance)
            {
                target.DoDamage(damage);

                OnAttack();
            }
        }
    }
}