using LootGame.Models;

namespace LootGame.Core
{
    public class LootGenerator
    {
        private static LootGenerator _instance;
        private Random _random;

        private LootGenerator() { _random = new Random(); }

        public static LootGenerator GetInstance()
        {
            if (_instance == null) _instance = new LootGenerator();
            return _instance;
        }

        public LootEntry Generate(LootTable table)
        {
            int totalWeight = table.GetTotalWeight();
            if (totalWeight == 0) return null;

            int roll = _random.Next(0, totalWeight);
            int currentWeight = 0;

            foreach (var entry in table.GetEntries())
            {
                currentWeight += entry.DropWeight;
                if (roll < currentWeight) return entry;
            }
            return null;
        }
    }
}