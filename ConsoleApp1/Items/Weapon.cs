using RpgInventory.Interfaces;

namespace RpgInventorySystem.Items
{
    public class Weapon : Item, IEquippable
    {
        public int Damage { get; private set; }
        public bool IsEquipped { get; private set; }
        public Weapon(int damage, string name, string description, double weight) : base(name,  description, weight)
        {
            Damage = damage;
        }
        public override void Use()
        {
            Console.WriteLine($"[Использование] Вы решили использовать {Name}.");
            Equip(); // Автоматически экипируем оружие при использовании
        }
        public void Equip()
        {
            if (IsEquipped)
            {
                Console.WriteLine($"{Name} уже экипировано!");
                return;
            }
            IsEquipped = true;
            Console.WriteLine($"[Экипировка] Вы взяли в руки {Name}. Урон увеличен на +{Damage}!");
        }
       public  void Unequip()
        {
            if (!IsEquipped) return;
            IsEquipped = false;
            Console.WriteLine($"[Снятие] Вы убрали {Name} в сумку.");
        }
    }
    
}