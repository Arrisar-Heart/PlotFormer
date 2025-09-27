using System;
using UnityEngine;

namespace PlotFormer.Game.Core.Mechanics.Health
{
    [Serializable]
    public class HealthControllerBase
    {
        [SerializeField] protected int maxHealth = 3;

        protected int CurrentHealth;

        public virtual void Init()
        {
            CurrentHealth = maxHealth;
        }

        public virtual int MaxHealth => maxHealth;

        public virtual int GetCurrentHealth() => CurrentHealth;

        public virtual bool IsAlive() => CurrentHealth > 0;

        public virtual void AddHealth(int amount)
        {
            CurrentHealth += amount;
        }

        public virtual void RemoveHealth(int amount)
        {
            CurrentHealth -= amount;
        }
    }
}