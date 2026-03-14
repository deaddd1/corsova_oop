using LootGame.Factory;
using LootGame.Models;

namespace LootGame.Core
{
    public class LootSystem
    {
        public LootTable Table { get; private set; }
        private LootEventFactory _factory;

        public void Initialize()
        {
            Table = new LootTable();
            _factory = new LootEventFactory();

            // Звичайний лут
            Table.AddEntry(new LootEntry { Name = "Мішок золота", DropWeight = 40, Rarity = Rarity.Common, Event = _factory.CreateCurrencyEvent(100) });
            Table.AddEntry(new LootEntry { Name = "Скарб короля", DropWeight = 5, Rarity = Rarity.Legendary, Event = _factory.CreateCurrencyEvent(1000) });
            Table.AddEntry(new LootEntry { Name = "Сталевий меч", DropWeight = 25, Rarity = Rarity.Uncommon, Event = _factory.CreateItemEvent(12.5) });
            Table.AddEntry(new LootEntry { Name = "Епічна броня", DropWeight = 10, Rarity = Rarity.Epic, Event = _factory.CreateItemEvent(35.0) });

            // Вороги (різні типи завдяки патерну Factory)
            Table.AddEntry(new LootEntry { Name = "Засідка Гоблінів", DropWeight = 10, Rarity = Rarity.Danger, Event = _factory.CreateEnemyEvent("Зграя диких гоблінів") });
            Table.AddEntry(new LootEntry { Name = "Гніздо Гулів", DropWeight = 7, Rarity = Rarity.Danger, Event = _factory.CreateEnemyEvent("Печерний Гуль") });
            Table.AddEntry(new LootEntry { Name = "Пробудження Гіганта", DropWeight = 2, Rarity = Rarity.Danger, Event = _factory.CreateEnemyEvent("Кам'яний Гігант") });
            Table.AddEntry(new LootEntry { Name = "Скриня-Мімік", DropWeight = 1, Rarity = Rarity.Danger, Event = _factory.CreateEnemyEvent("Мімік") });
        }
    }
}