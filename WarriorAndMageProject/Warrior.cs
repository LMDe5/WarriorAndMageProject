using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WarriorAndMageProject
{
    internal class Warrior : Player
    {
        private int rage;
        private int strength;
        public int Strength { get { return strength; } }
        private const int strengthMultiplier = 20;

        public Warrior(int maxHealth, int baseDamage, int strength, string name, Inventory inventory) : base(maxHealth, baseDamage, name, inventory)
        {
            rage = 0;
            this.strength = strength;
            this.baseDamage = baseDamage + strengthMultiplier * strength;
        }

        public override void Attack()
        {
            throw new NotImplementedException();
        }

        public override void ApplyDamage(int damage)
        {
            throw new NotImplementedException();
        }
        public void ApplyStrengthBonus(int value)
        {
            strength += value;
            Console.WriteLine($"Воин получил бонус! Его strength: {strength}");
        }
        public void RemoveStrengthBonus(int value)
        {
            strength -= value;
            Console.WriteLine($"strength воина теперь: {strength}");
        }
    }
}
