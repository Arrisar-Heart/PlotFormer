using System;
using UnityEngine;

namespace PlotFormer.Game.Core.Mechanics.Health
{
    [Serializable]
    public class HealthControllerBase
    {
        [SerializeField] protected int maxHealth = 3;

        public int CurrentHealth { get; protected set; }

        public virtual void Init()
        {
            CurrentHealth = maxHealth;
        }

        public virtual int MaxHealth => maxHealth;

        public virtual bool IsAlive() => CurrentHealth > 0;

        public virtual void AddHealth(int amount)
        {
            CurrentHealth += amount;
            FixHealth();
        }

        public virtual void RemoveHealth(int amount)
        {
            CurrentHealth -= amount;
            FixHealth();
        }

        protected virtual void FixHealth() => CurrentHealth = Mathf.Max(CurrentHealth, 0);
    }
}