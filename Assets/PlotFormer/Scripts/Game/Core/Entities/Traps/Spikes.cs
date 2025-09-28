using UnityEngine;
using PlotFormer.Game.Interfaces;
using PlotFormer.Game.Core.Mechanics.Attack;

namespace PlotFormer.Game.Core.Entities.Traps
{
    [RequireComponent(typeof(Collider2D))]
    public class Spikes : MonoBehaviour
    {
        [SerializeField] private AttackControllerBase attackController = new();

        private void OnCollisionStay2D(Collision2D collision)
        {
            if (collision.collider.TryGetComponent<IDamageable>(out var damageable))
            {
                attackController.Attack(damageable);
            }
        }
    }
}