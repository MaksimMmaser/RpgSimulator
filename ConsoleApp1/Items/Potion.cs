namespace RpgInventorySystem.Items {
    public class Potion : Item
    {
        public int HealAmount { get; private set; }
        public Potion(int healAmount, string name, string description, double weight) : base(name, description, weight)
        {
            HealAmount = healAmount;
        }
        public override void Use()
        {
            Console.WriteLine($"[Использование] Вы выпили {Name}. Восстановлено {HealAmount} единиц здоровья!");
        }
    }
    }

