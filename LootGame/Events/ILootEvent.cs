using LootGame.Core;
using LootGame.Models;

namespace LootGame.Events
{
    public interface ILootEvent
    {
        void Execute(GameManager gm, LootEntry entry);
    }
}