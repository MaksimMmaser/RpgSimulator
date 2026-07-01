using RpgInventorySystem.Core;
using RpgInventorySystem.Items;

public class Hero
{
    public string Name { get; set; }
    public int Health { get; set; }
    public Inventory BackPack { get; private set; }
    public Weapon EquippedWeapon { get; private set; }
    public Hero(string name, int health, double maxWeight)
    {
        Name = name;
        Health = health;
        BackPack = new Inventory(maxWeight);
        EquippedWeapon = null;
    }
    public void ChangeWeapon(Weapon newWeapon)
    {
        if(EquippedWeapon != null)
        {
            EquippedWeapon.Unequip();
        }
        EquippedWeapon = newWeapon;
        if(EquippedWeapon != null)
        {
            EquippedWeapon.Equip();
        }
    }
}