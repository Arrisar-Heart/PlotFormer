using PlotFormer.Game.Core.Entities.Player;

namespace PlotFormer.Game.Core.Mechanics.Attack
{
    public class PlayerAttackController : AttackControllerBase
    {
        protected PlayerAnimator PlayerAnimator;

        protected virtual void Awake()
        {
            PlayerAnimator = GetComponent<PlayerAnimator>();
        }

        public override void Attack()
        {
            if (!CanAttack) return;

            PlayerAnimator.Attack();

            OnAttack();
        }
    }
}