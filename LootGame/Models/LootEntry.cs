using LootGame.Events;

namespace LootGame.Models
{
    public class LootEntry
    {
        public string Name { get; set; }
        public int DropWeight { get; set; }
        public Rarity Rarity { get; set; }
        public ILootEvent Event { get; set; }
    }
}