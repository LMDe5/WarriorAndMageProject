using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WarriorAndMageProject
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Inventory inventory = new Inventory();
            Warrior warrior = new Warrior(100, 10, 10, "PiSkar", inventory);
            Mage mage = new Mage(80, 10, 10, "TimLX", inventory);
            EquipmentManager warriorEM = new EquipmentManager(warrior);
            EquipmentManager mageEM = new EquipmentManager(mage);

            Armor warriorHelmet = new Armor("Шлем воина", "Тяжелый шлем", "Head", 5, 0, 10, "Warrior");
            Armor mageHelmet = new Armor("Шлем мага", "Легкий шлем", "Head", 0, 5, 5, "Mage");
            Armor warriorChest = new Armor("Кираса воина", "Тяжелая кираса", "Torse", 10, 0, 20, "Warrior");
            Armor mageChest = new Armor("Мантия мага", "Легкая мантия", "Torse", 0, 10, 10, "Mage");

            Weapon sword = new Weapon("меч", "- - - ", 10);
            Weapon staff = new Weapon("посох", "- - - ", 10);

            Ring mageRing = new Ring("Кольцо мага", "Кольцо с рубином", 10, "Mage");
            Necklace warriorNecklace = new Necklace("Ожерелье воина", "Стальное ожерелье", 10, "Warrior");

            Console.WriteLine("1");
            mageEM.EquipWeapon(staff);
            warriorEM.EquipWeapon(sword);
            Console.WriteLine("");
            Console.ReadLine();
            Console.WriteLine("2");
            warriorEM.EquipRings(mageRing);
            warriorEM.EquipNecklace(warriorNecklace);
            Console.WriteLine("");
            Console.ReadLine();
            Console.WriteLine("3");
            mageEM.EquipRings(mageRing);
            mageEM.EquipNecklace(warriorNecklace);
            mageEM.EquipRings(mageRing);
            mageEM.EquipRings(mageRing);
            Console.WriteLine("");
            Console.ReadLine();
            Console.WriteLine("4");
            warriorEM.EquipArmor(mageHelmet);
            warriorEM.EquipArmor(warriorHelmet);
            warriorEM.EquipArmor(warriorChest);
            warriorEM.EquipArmor(mageChest);
            warriorEM.EquipArmor(warriorHelmet);
            warriorEM.EquipArmor(warriorChest);
            Console.WriteLine("");
            Console.ReadLine();
            Console.WriteLine("5");
            mageEM.EquipArmor(warriorHelmet);
            mageEM.EquipArmor(mageHelmet);
            mageEM.EquipArmor(mageChest);
            mageEM.EquipArmor(warriorChest);
            mageEM.EquipArmor(mageHelmet);
            mageEM.EquipArmor(mageChest);
        }
    }
}
