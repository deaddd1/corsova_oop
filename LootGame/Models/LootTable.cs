namespace LootGame.Models
{
    public class LootTable
    {
        private List<LootEntry> _entries = new List<LootEntry>();

        public void AddEntry(LootEntry entry) => _entries.Add(entry);
        public List<LootEntry> GetEntries() => _entries;
        public int GetTotalWeight() => _entries.Sum(e => e.DropWeight);
    }
}