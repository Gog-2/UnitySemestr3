using System;

namespace DesignPatterns.MVC
{
    public class PlayerModel
    {
        public int Health { get; private set; }
        public int MaxHealth { get; private set; }
        public int Damage { get; private set; }
        public bool IsDead { get; private set; }

        public event Action<int, int> HealthChanged;
        public event Action Dead;

        public PlayerModel(int maxHealth, int damage)
        {
            MaxHealth = maxHealth;
            Health = maxHealth;
            Damage = damage;
        }

        public void TakeDamage(int damage)
        {
            if (IsDead)
            {
                return;
            }

            Health -= damage;

            if (Health < 0)
            {
                Health = 0;
            }

            HealthChanged?.Invoke(Health, MaxHealth);

            if (Health > 0)
            {
                return;
            }

            IsDead = true;
            Dead?.Invoke();
        }
    }
}
