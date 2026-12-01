using System;

namespace Game
{
    public class Enemy
    {
        public string Name { get; private set; } = "";
        public int Health { get; private set; }
        public int AttackPower { get; private set; }

        public Enemy(string name, int health, int attackPower)
        {
            Name = string.IsNullOrWhiteSpace(name) ? "Enemy" : name.Trim();
            Health = health < 1 ? 1 : health;
            AttackPower = attackPower < 0 ? 0 : attackPower;
        }

        public void TakeDamage(int amount)
        {
            if (amount <= 0)
            {
                return;
            }
            if (amount >= Health)
            {
                Health = 0;
            }
            else
            {
                Health -= amount;
            }
        }
    }
}
