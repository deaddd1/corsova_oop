using LootGame.Events;

namespace LootGame.Factory
{
    public class LootEventFactory
    {
        public ILootEvent CreateItemEvent(double weight) => new ItemEvent(weight);
        public ILootEvent CreateCurrencyEvent(int amount) => new CurrencyEvent(amount);
        public ILootEvent CreateEnemyEvent(string enemyType) => new SpawnEnemyEvent(enemyType);
    }
}