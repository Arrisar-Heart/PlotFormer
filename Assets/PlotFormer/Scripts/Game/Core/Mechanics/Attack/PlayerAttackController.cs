using System;
using UnityEngine;
using PlotFormer.Game.Sound;
using System.Collections.Generic;
using PlotFormer.Game.Interfaces;
using PlotFormer.Game.ServiceLocator;
using PlotFormer.Game.Core.Entities.Player;
using PlotFormer.Game.Core.Mechanics.Movement;

namespace PlotFormer.Game.Core.Mechanics.Attack
{
    [Serializable]
    public class PlayerAttackController : AttackControllerBase
    {
        [Space]
        public float attackRadius = 0.35f;

        public Vector2 attackOffset = new(0.2f, 0);

        public LayerMask attackLayer;

        protected GameObject Owner;
        protected MovementControllerBase OwnerMovement;
        protected PlayerAnimator OwnerAnimator;

        public virtual void Init(GameObject owner, MovementControllerBase movement, PlayerAnimator animator)
        {
            Owner = owner;
            OwnerMovement = movement;
            OwnerAnimator = animator;
        }

        public override void Attack()
        {
            if (!CanAttack) return;

            OwnerAnimator.Attack();

            var hitResults = new List<Collider2D>();
            Physics2D.OverlapCircle(
                (Vector2)Owner.transform.position + OwnerMovement.Forward * attackOffset, attackRadius,
                new ContactFilter2D { layerMask = attackLayer, useLayerMask = true }, hitResults
            );

            foreach (var hitResult in hitResults)
            {
                if (hitResult.CompareTag("Enemy") &&
                    hitResult.TryGetComponent<IDamageable>(out var damageable))
                {
                    damageable.DoDamage(damage);
                }
            }

            if (ServiceRegistry.Current.TryGet<SoundManager>(out var soundManager))
            {
                soundManager.PlaySFxSound(SoundType.PlayerAttack);
            }

            OnAttack();
        }
    }
}