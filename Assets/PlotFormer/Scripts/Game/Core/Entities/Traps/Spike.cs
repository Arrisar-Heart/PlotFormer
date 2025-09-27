using UnityEngine;
using PlotFormer.Game.Interfaces;
using PlotFormer.Game.Core.Mechanics.Attack;

namespace PlotFormer.Game.Core.Entities.Traps
{
    [RequireComponent(typeof(Collider2D), typeof(AttackControllerBase))]
    public class Spike : MonoBehaviour
    {
        private AttackControllerBase _attackController;

        private void Awake()
        {
            _attackController = GetComponent<AttackControllerBase>();
        }

        private void OnCollisionStay2D(Collision2D collision)
        {
            if (collision.collider.TryGetComponent<IDamageable>(out var damageable))
            {
                _attackController.Attack(damageable);
            }
        }
    }
}