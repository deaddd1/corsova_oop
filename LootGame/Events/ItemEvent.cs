using LootGame.Core;
using LootGame.Models;
using LootGame.UI;

namespace LootGame.Events
{
    public class ItemEvent : ILootEvent
    {
        private double _itemWeight;
        public ItemEvent(double itemWeight) { _itemWeight = itemWeight; }

        public void Execute(GameManager gm, LootEntry entry)
        {
            ConsoleMenu.PrintColored($"[ПРЕДМЕТ]: Ви знайшли {entry.Name} ({_itemWeight} кг)!", entry.Rarity);
            Item newItem = new Item(entry.Name, _itemWeight, entry.Rarity);
            ConsoleMenu.ShowLootChoice(gm, newItem);
        }
    }
}