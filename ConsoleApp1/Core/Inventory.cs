using System.Linq;
using RpgInventorySystem.Items;
namespace RpgInventorySystem.Core
{
    public class Inventory
    {
        private readonly List<Item> _items = new List<Item>();
        public double MaxWeight { get; private set; }
        public Inventory(double maxWeight)
        {
            MaxWeight = maxWeight;
        }
        public double CurrentWeight => _items.Sum(item => item.Weight);
        public bool AddItem(Item item)
        {
            if (item.Weight + CurrentWeight <= MaxWeight)
            {
                _items.Add(item);
                Console.WriteLine("The item has been added succesfully!");
                return true;
            }
            else
            {
                Console.WriteLine("There is a overweight!");
                return false;
            }
        }
        public void ShowInventory()
        {
            Console.WriteLine($"\n--- Твой инвентарь (Загрузка: {CurrentWeight:F1} / {MaxWeight} кг) ---");
            if (_items.Count ==0)
            {
                {
                    Console.WriteLine("Инвентарь пуст.");
                    return;
                }
            }
            foreach (var item in _items)
            {
                Console.WriteLine($"- {item.Name} ({item.Weight} кг) — {item.Description}");
            }
        }
    }
}
