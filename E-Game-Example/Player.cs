using System;
using System.Collections.Generic;
using System.Text;

namespace Game
{
public class Player
    {
        public string Name { get; private set; } = "";
        public int MaxHealth { get; private set; }
        public int Health { get; private set; }
        public int AttackPower {  get; private set; }
        public int Potions { get; private set; }
        //public bool HasKey { get; private set; }

        public bool HasKey {
            get
            {
                return HasItem("Brass Key");
            }
        }


        public List<Item> Inventory { get; private set; }

        public Player(string name)
        {
            Name = string.IsNullOrWhiteSpace(name)
                ? "Hero"
                : name.Trim();
 
            MaxHealth = 30;
            Health = MaxHealth;
            AttackPower = 8;
            Potions = 2;
            Inventory = new List<Item>();
            //HasKey = false;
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

        public bool UsePotion()
        {
            if (Potions <= 0 || Health == 0 || Health == MaxHealth)
            {
                return false;
            }

            Potions--;
            Health += 12;

            if (Health > MaxHealth)
            {
                Health = MaxHealth;
            }

            return true;
        }

        public void CollectKey()
        {
            Item key = new Item("Brass key", "A dusty old brass key. It looks like it may work in the lock on the exit.");
            AddItem(key);
            //HasKey = true;
        }

        public bool AddItem(Item item)
        {
            if (item == null || HasItem(item.Name))
            {
                return false;
            }

            Inventory.Add(item);
            return true;
        }

        public bool HasItem(string itemName)
        {
            if (string.IsNullOrWhiteSpace(itemName)){
                return false;
            }

            foreach (Item item in Inventory)
            {
                if (string.Equals(item.Name, itemName.Trim(),
                    StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            //in case entire list was checked without finding a matching item
            return false;
        }
    }
}