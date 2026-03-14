namespace LootGame.Models
{
    public class Item
    {
        public string Name { get; set; }
        public double PhysicalWeight { get; set; }
        public Rarity Rarity { get; set; }

        public Item(string name, double weight, Rarity rarity)
        {
            Name = name; PhysicalWeight = weight; Rarity = rarity;
        }
    }
}
