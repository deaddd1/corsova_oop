using LootGame.Core;
using LootGame.Models;

namespace LootGame.Events
{
    public class CurrencyEvent : ILootEvent
    {
        private int _amount;
        public CurrencyEvent(int amount) { _amount = amount; }

        public void Execute(GameManager gm, LootEntry entry)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"[ЗОЛОТО]: Ви знайшли {_amount} монет!");
            Console.ResetColor();
            gm.PlayerInventory.Gold += _amount;
        }
    }
}