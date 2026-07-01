using System;
using RpgInventorySystem.Items;
using RpgInventorySystem.Core;
class Program
{
    static void Main(string[] args)
    {
        Inventory myFirstInventory = new Inventory(15);
        Weapon sword = new Weapon(25, "Sword", "Стальной меч", 5);
        //Weapon hammer = new Weapon(35, "Hammer","The simple hammer", 12);
        Weapon bow = new Weapon(15, "Bow", "Эльфийский лук", 3);
        Potion potion = new Potion(50, "Зелье здоровья", "Восстанавливает здоровье на 50", 0.5);
        myFirstInventory.ShowInventory();
        myFirstInventory.AddItem(sword);
        myFirstInventory.AddItem(bow);
        myFirstInventory.ShowInventory();
        Hero Grisha = new Hero("Григорий Баптист", 200, 30);
        Grisha.BackPack.AddItem(sword);
        Grisha.BackPack.AddItem(potion);
        Grisha.BackPack.AddItem(bow);
        Grisha.ChangeWeapon(sword);
        Grisha.ChangeWeapon(bow);
        Grisha.BackPack.ShowInventory();
    }
}