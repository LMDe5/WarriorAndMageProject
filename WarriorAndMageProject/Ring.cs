using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace WarriorAndMageProject
{
    internal class Ring : Item
    {
        private int intelligenceBonus;
        private string requiredClass;
        public int IntelligenceBonus { get { return intelligenceBonus;  } }
        public string RequiredClass { get { return requiredClass; } }

        public Ring(string name, string description, int intelligenceBonus, string requiredClass) : base(1, name, description)
        {
            this.intelligenceBonus = intelligenceBonus;
            this.requiredClass = requiredClass;
        }
    }
}
