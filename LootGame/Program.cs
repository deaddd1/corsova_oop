using System.Text;
using LootGame.Core;
using LootGame.UI;

namespace LootGame
{
    class Program
    {
        static void Main(string[] args)
        {
            // Для правильного відображення кирилиці в консолі
            Console.OutputEncoding = Encoding.UTF8;

            GameManager gm = new GameManager();
            gm.Start();

            ConsoleMenu.ShowMainMenu(gm);
        }
    }
}