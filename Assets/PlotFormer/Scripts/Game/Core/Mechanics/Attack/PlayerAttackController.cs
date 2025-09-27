using System;
using UnityEngine;
using PlotFormer.Game.Sound;
using PlotFormer.Game.ServiceLocator;
using PlotFormer.Game.Core.Entities.Player;

namespace PlotFormer.Game.Core.Mechanics.Attack
{
    [Serializable]
    public class PlayerAttackController : AttackControllerBase
    {
        protected GameObject Owner;
        protected PlayerAnimator OwnerAnimator;

        public virtual void Init(GameObject owner, PlayerAnimator animator)
        {
            Owner = owner;
            OwnerAnimator = animator;
        }

        public override void Attack()
        {
            if (!CanAttack) return;

            OwnerAnimator.Attack();

            if (ServiceRegistry.Current.TryGet<SoundManager>(out var soundManager))
            {
                soundManager.PlaySFxSound(SoundType.PlayerAttack, Owner.transform.position);
            }

            OnAttack();
        }
    }
}