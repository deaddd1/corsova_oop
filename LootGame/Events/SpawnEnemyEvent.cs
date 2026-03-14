using LootGame.Core;
using LootGame.Models;

namespace LootGame.Events
{
    public class SpawnEnemyEvent : ILootEvent
    {
        private string _enemyType;
        public SpawnEnemyEvent(string enemyType) { _enemyType = enemyType; }

        public void Execute(GameManager gm, LootEntry entry)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[АМБУШ!]: З темряви з'являється {_enemyType}!");
            
            // Додамо трохи інтерактивності залежно від ворога
            if (_enemyType.Contains("Гігант"))
                Console.WriteLine("Земля тремтить від його кроків. Краще тікати!");
            else if (_enemyType.Contains("Мімік"))
                Console.WriteLine("Скриня раптом відрощує зуби і кусає вас за руку!");
            else
                Console.WriteLine("Ви готуєте зброю до бою.");
                
            Console.ResetColor();
        }
    }
}