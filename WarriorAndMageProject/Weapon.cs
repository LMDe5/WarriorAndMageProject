using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WarriorAndMageProject
{
    internal class Weapon : Item
    {
        private int baseDamage;
        public int BaseDamage { get { return baseDamage; } }


        public Weapon(string name, string description, int baseDamage) : base(1, name, description)
        {
            this.baseDamage = baseDamage;
        }

    }
}
