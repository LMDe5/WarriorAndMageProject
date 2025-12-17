using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Security;
using System.Text;
using System.Threading.Tasks;

namespace WarriorAndMageProject
{
    internal class Armor : Item
    {
        private string type;
        private int protection;
        private int intelligenceBonus;
        private int strengthBonus;
        private string requiredClass;
        public string RequiredClass { get { return  requiredClass; } } 
        public int IntelligenceBonus { get { return intelligenceBonus; } }
        public string Type { get { return type; } }
        public int Protection { get { return protection; } }
        public int StrengthBonus { get { return strengthBonus; } }

        public Armor(string name, string description, string type, int protection,int intelligenceBonus, int strengthBonus, string requiredClass) : base(1, name, description)
        {
            this.type = type;
            this.protection = protection;
            this.intelligenceBonus = intelligenceBonus;
            this.strengthBonus = strengthBonus;
            this.requiredClass = requiredClass;
        }

    }
}
