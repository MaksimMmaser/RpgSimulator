namespace RpgInventory.Interfaces
{
    public interface IEquippable
    {
        public bool IsEquipped { get; }
        public void Equip();
        public void Unequip();
    }
}