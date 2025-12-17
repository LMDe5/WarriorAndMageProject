using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace WarriorAndMageProject
{
    internal class EquipmentManager
    {
        private Armor[] equippedArmor = new Armor[5];
        private Ring[] equippedRings = new Ring[2];
        private Weapon[] equippedWeapon = new Weapon[1];
        private Necklace[] equippedNecklace = new Necklace[1];
        private Player player;
        public EquipmentManager(Player player)
        {
            this.player = player;
        }

        public void EquipArmor(Armor armor)
        {
            //if (!(armor is IEqupable))
            //{
            //    Console.WriteLine("Данную броню нельзя надеть!");
            //    return;
            //}
            if (!(CheckPlayerClass(armor, player)))
            {
                Console.WriteLine($"Данная броня предназначана для класса {armor.RequiredClass}");
                return;
            }
            if (armor.Type == "Head")
            {
                if (equippedArmor[0] == null)
                {
                    equippedArmor[0] = armor;
                    Console.WriteLine("Броня надета!");
                    ApplyArmorBonus(armor, player);
                }
                else
                {
                    Console.WriteLine("У вас уже надет шлем! Давайте его поменяем!");
                    RemoveArmorBonus(equippedArmor[0], player);
                    equippedArmor[0] = armor;
                    Console.WriteLine("Броня надета!");
                    ApplyArmorBonus(armor, player);
                }
            }
            if (armor.Type == "Torse")
            {
                if (equippedArmor[1] == null)
                {
                    equippedArmor[1] = armor;
                    Console.WriteLine("Броня надета!");
                    ApplyArmorBonus(armor, player);
                }
                else
                {
                    Console.WriteLine("У вас уже надет нагрудник! Давайте его поменяем!");
                    RemoveArmorBonus(equippedArmor[1], player);
                    equippedArmor[1] = armor;
                    Console.WriteLine("Броня надета!");
                    ApplyArmorBonus(armor, player);
                }
            }
            if (armor.Type == "Arms")
            {
                if (equippedArmor[2] == null)
                {
                    equippedArmor[2] = armor;
                    Console.WriteLine("Броня надета!");
                    ApplyArmorBonus(armor, player);
                }
                else
                {
                    Console.WriteLine("У вас уже надета защита рук! Давайте её поменяем!");
                    RemoveArmorBonus(equippedArmor[2], player);
                    equippedArmor[2] = armor;
                    Console.WriteLine("Броня надета!");
                    ApplyArmorBonus(armor, player);
                }
            }
            if (armor.Type == "Legs")
            {
                if (equippedArmor[3] == null)
                {
                    equippedArmor[3] = armor;
                    Console.WriteLine("Броня надета!");
                    ApplyArmorBonus(armor, player);
                }
                else
                {
                    Console.WriteLine("У вас уже надета защита ног! Давайте её поменяем!");
                    RemoveArmorBonus(equippedArmor[3], player);
                    equippedArmor[3] = armor;
                    Console.WriteLine("Броня надета!");
                    ApplyArmorBonus(armor, player);
                }
            }
            if (armor.Type == "Foot")
            {
                if (equippedArmor[4] == null)
                {
                    equippedArmor[4] = armor;
                    Console.WriteLine("Броня надета!");
                    ApplyArmorBonus(armor, player);
                }
                else
                {
                    Console.WriteLine("У вас уже надеты ботинки! Давайте их поменяем!");
                    RemoveArmorBonus(equippedArmor[4], player);
                    equippedArmor[4] = armor;
                    Console.WriteLine("Броня надета!");
                    ApplyArmorBonus(armor, player);
                }
            }
        }
        public void UnEquipArmor(Armor armor)
        {
            if (armor.Type == "Head")
            {
                if (equippedArmor[0] != null)
                {
                    equippedArmor[0] = null;
                    Console.WriteLine("Броня снята!");
                    RemoveArmorBonus(armor, player);
                }
                else
                {
                    Console.WriteLine("У вас и так нет шлема!");
                }
            }
            if (armor.Type == "Torse")
            {
                if (equippedArmor[1] != null)
                {
                    equippedArmor[1] = null;
                    Console.WriteLine("Броня снята!");
                    RemoveArmorBonus(armor, player);
                }
                else
                {
                    Console.WriteLine("У вас и так нет нагрудника!");
                }
            }
            if (armor.Type == "Arms")
            {
                if (equippedArmor[2] != null)
                {
                    equippedArmor[2] = null;
                    Console.WriteLine("Броня снята!");
                    RemoveArmorBonus(armor, player);
                }
                else
                {
                    Console.WriteLine("У вас и так нет защиты рук!");
                }
            }
            if (armor.Type == "Legs")
            {
                if (equippedArmor[3] != null)
                {
                    equippedArmor[3] = null;
                    Console.WriteLine("Броня снята!");
                    RemoveArmorBonus(armor, player);
                }
                else
                {
                    Console.WriteLine("У вас и так нет защиты ног!");
                }
            }
            if (armor.Type == "Foot")
            {
                if (equippedArmor[4] != null)
                {
                    equippedArmor[4] = null;
                    Console.WriteLine("Броня снята!");
                    RemoveArmorBonus(armor, player);
                }
                else
                {
                    Console.WriteLine("У вас и так нет защитных ботинок!");
                }
            }
        }

        public void EquipWeapon(Weapon weapon)
        {
            //if (!(weapon is IEqupable))
            //{
            //    Console.WriteLine("Это оружие нельзя экипировать");
            //}
            if (equippedWeapon[0] == null)
            {
                equippedWeapon[0] = weapon;
                Console.WriteLine($"Оружие {weapon.Name} добавлено!");
            }
            else
            {
                Console.WriteLine("У вас уже есть оружие! Давайте его поменяем!");
                equippedWeapon[0] = weapon;
                Console.WriteLine($"Оружие заменено на {weapon.Name}");
            }
        }
        public void UnEquipWeapon(Weapon weapon)
        {
            if (equippedWeapon[0] != null)
            {
                equippedWeapon[0] = null;
                Console.WriteLine($"Оружие {weapon.Name} удалено!");
            }
            else
            {
                Console.WriteLine("У вас нет оружия!");
            }
        }

        public void EquipRings(Ring ring)
        {
            //if (!(ring is IEqupable))
            //{
            //    Console.WriteLine("Данное кольцо нельзя надеть!");
            //    return;
            //}
            if (!(CheckPlayerClass(ring, player)))
            {
                Console.WriteLine("Данное кольцо не предназначано для вашего класса!");
                return;
            }
            int cnt = 0;
            for (int i = 0; i < equippedRings.Length; i++)
            {
                if (equippedRings[i] == null)
                {
                    equippedRings[i] = ring;
                    Console.WriteLine("Кольцо надето!");
                    ApplyRingBonus(ring, player);
                    return;
                }
                else
                {
                    cnt++;
                }
            }
            if (cnt == 2)
            {
                Console.WriteLine("У вас уже надеты кольца! Введите номер кольца, которое будет заменено:");
                Console.WriteLine("1" + " " + equippedRings[0].Name);
                Console.WriteLine("2" + " " + equippedRings[1].Name);
                int index = IntInput(1, 2) - 1;
                RemoveRingBonus(equippedRings[index], player);
                equippedRings[index] = ring;
                Console.WriteLine("Кольцо надето!");
                ApplyRingBonus(ring, player);
            }
        }
        public void UnEquipRings(Ring ring)
        {
            if (equippedRings[0] != null && equippedRings[1] != null)
            {
                Console.WriteLine("У вас и так нет колец!"); 
                return;
            }
            while (true)
            {
                Console.WriteLine("Введите номер кольца, которое хотели бы снять:");
                Console.WriteLine("1" + equippedRings[0]);
                Console.WriteLine("2" + equippedRings[1]);
                int index = IntInput(1, 2) - 1;
                if (equippedRings[index] != null)
                {
                    RemoveRingBonus(equippedRings[index], player);
                    Console.WriteLine("Ожерелье снято!");
                    equippedRings[index] = null;
                    return;
                }
                Console.WriteLine("Введен неверный формат!");
            }
        }

        public void EquipNecklace(Necklace necklace)
        {
            //if (!(necklace is IEqupable))
            //{
            //    Console.WriteLine("Данное ожерелье нельзя надеть!");
            //    return;
            //}
            if (!(CheckPlayerClass(necklace, player)))
            {
                Console.WriteLine("Данное ожерелье не предназначано для вашего класса!");
                return;
            }
            if (equippedNecklace[0] == null)
            {
                equippedNecklace[0] = necklace;
                Console.WriteLine("Ожерелье надето!");
                ApplyNecklaceBonus(necklace, player);
            }
            else
            {
                Console.WriteLine("У вас уже надето ожерелье! Давайте его поменяем!");
                RemoveNecklaceBonus(equippedNecklace[0], player);
                equippedNecklace[0] = necklace;
                Console.WriteLine("Ожерелье надето!");
                ApplyNecklaceBonus(necklace, player);
            }
        }
        public void UnEquipNecklace(Necklace necklace)
        {
            if (equippedNecklace[0] != null)
            {
                equippedNecklace[0] = null;
                Console.WriteLine("Ожерелье снято!");
                RemoveNecklaceBonus(necklace, player);
            }
            else
            {
                Console.WriteLine("У вас нет ожереья!");
            }
        }

        public bool CheckPlayerClass(Armor armor, Player player)
        {
            if (player is Warrior)
            {
                return armor.RequiredClass == "Warrior";
            }
            if (player is Mage)
            {
                return armor.RequiredClass == "Mage";
            }
            return false;
        }
        public bool CheckPlayerClass(Ring ring, Player player)
        {
            if (player is Warrior)
            {
                return ring.RequiredClass == "Warrior";
            }
            if (player is Mage)
            {
                return ring.RequiredClass == "Mage";
            }
            return false;
        }
        public bool CheckPlayerClass(Necklace necklace, Player player)
        {
            if (player is Warrior)
            {
                return necklace.RequiredClass == "Warrior";
            }
            if (player is Mage)
            {
                return necklace.RequiredClass == "Mage";
            }
            return false;
        }
        public void ApplyArmorBonus(Armor armor, Player player)
        {
            if (player is Warrior warrior)
            {
                warrior.ApplyStrengthBonus(armor.StrengthBonus);
            }
            if (player is Mage mage)
            {
                mage.ApplyIntelligenceBonus(armor.IntelligenceBonus);
            }
        }
        public void RemoveArmorBonus(Armor armor, Player player)
        {
            if (player is Warrior warrior)
            {
                warrior.RemoveStrengthBonus(armor.StrengthBonus);
            }
            if (player is Mage mage)
            {
                mage.RemoveIntelligenceBonus(armor.IntelligenceBonus);
            }
        }
        public void ApplyRingBonus(Ring ring, Player player)
        {
            if (player is Mage mage)
            {
                mage.ApplyIntelligenceBonus(ring.IntelligenceBonus);
            }
        }
        public void RemoveRingBonus(Ring ring, Player player)
        {
            if (player is Mage mage)
            {
                mage.RemoveIntelligenceBonus(ring.IntelligenceBonus);
            }
        }
        public void ApplyNecklaceBonus(Necklace necklace, Player player)
        {
            if (player is Mage mage)
            {
                mage.ApplyIntelligenceBonus(necklace.StrengthBonus);
            }
        }
        public void RemoveNecklaceBonus(Necklace necklace, Player player)
        {
            if (player is Mage mage)
            {
                mage.RemoveIntelligenceBonus(necklace.StrengthBonus);
            }
        }

        public static int IntInput(int minValue, int maxValue)
        {
            int result;
            while (true)
            {
                Console.WriteLine($"Введите целое число от {minValue} до {maxValue}:");
                if ( (int.TryParse(Console.ReadLine(), out result)) && (result >= minValue) && (result <= maxValue) )
                {
                    return result;
                }
                else
                {
                    Console.WriteLine("Введен неверный формат!");
                }
            }
        }
    }
}
