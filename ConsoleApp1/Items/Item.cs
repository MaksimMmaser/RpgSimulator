namespace RpgInventorySystem.Items
{
    public abstract class Item
    {
        public string Name { get; set; }
        public string Description { get; protected set; }
    public double Weight { get; protected set; }
        protected Item(string name, string description, double weight)
        {
            Name = name;
            Description = description;
            Weight = weight;
        }
        public abstract void Use();
    }
}