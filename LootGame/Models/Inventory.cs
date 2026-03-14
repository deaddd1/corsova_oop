namespace LootGame.Models
{
    public class Inventory
    {
        public List<Item> Items { get; private set; } = new List<Item>();
        public double MaxWeight { get; private set; } = 100.0;
        public int Gold { get; set; } = 0;

        public double CurrentWeight => Items.Sum(i => i.PhysicalWeight);

        public bool TryAddItem(Item item)
        {
            if (CurrentWeight + item.PhysicalWeight > MaxWeight) return false;
            Items.Add(item);
            return true;
        }
    }
}