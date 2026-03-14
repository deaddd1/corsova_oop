using LootGame.Models;

namespace LootGame.Core
{
    public class GameManager
    {
        public Inventory PlayerInventory { get; private set; }
        public LootSystem GameLootSystem { get; private set; }
        public int ChestsOpened { get; private set; }
        public Dictionary<string, int> ItemsFoundStats { get; private set; }

        public GameManager()
        {
            PlayerInventory = new Inventory();
            GameLootSystem = new LootSystem();
            ItemsFoundStats = new Dictionary<string, int>();
        }

        public void Start() => GameLootSystem.Initialize();

        public void OpenChest()
        {
            ChestsOpened++;
            var generator = LootGenerator.GetInstance();
            var drop = generator.Generate(GameLootSystem.Table);

            if (drop != null)
            {
                if (!ItemsFoundStats.ContainsKey(drop.Name)) ItemsFoundStats[drop.Name] = 0;
                ItemsFoundStats[drop.Name]++;
                drop.Event.Execute(this, drop);
            }
        }
    }
}