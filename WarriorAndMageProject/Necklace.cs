using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WarriorAndMageProject
{
    internal class Necklace : Item
    {
        private int strengthBonus;
        private string requiredClass;
        public int StrengthBonus { get { return strengthBonus;; } }
        public string RequiredClass { get { return requiredClass; } }

        public Necklace(string name, string description, int strengthBonus, string requiredClass) : base(1, name, description)
        {
            this.strengthBonus = strengthBonus;
            this.requiredClass = requiredClass;
        }
    }
}
