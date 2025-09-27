using System;
using PlotFormer.Game.Sound;
using PlotFormer.Game.ServiceLocator;
using PlotFormer.Game.Core.Entities.Player;

namespace PlotFormer.Game.Core.Mechanics.Attack
{
    [Serializable]
    public class PlayerAttackController : AttackControllerBase
    {
        protected PlayerAnimator OwnerAnimator;

        public virtual void Init(PlayerAnimator animator)
        {
            OwnerAnimator = animator;
        }

        public override void Attack()
        {
            if (!CanAttack) return;

            OwnerAnimator.Attack();

            if (ServiceRegistry.Current.TryGet<SoundManager>(out var soundManager))
            {
                soundManager.PlaySFxSound(SoundType.PlayerAttack);
            }

            OnAttack();
        }
    }
}