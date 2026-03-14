using LootGame.Core;
using LootGame.Models;

namespace LootGame.UI
{
    public static class ConsoleMenu
    {
        public static void ShowMainMenu(GameManager gm)
        {
            bool isRunning = true;
            while (isRunning)
            {
                Console.Clear();
                Console.WriteLine("╔══════════════════════╗");
                Console.WriteLine("║      LOOT SYSTEM     ║");
                Console.WriteLine("╠══════════════════════╣");
                Console.WriteLine("║ 1 - Відкрити скриню  ║");
                Console.WriteLine("║ 2 - Інвентар         ║");
                Console.WriteLine("║ 3 - Шанси луту       ║");
                Console.WriteLine("║ 4 - Статистика       ║");
                Console.WriteLine("║ 5 - Вихід            ║");
                Console.WriteLine("╚══════════════════════╝");
                Console.Write("\nОберіть дію: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": ShowOpeningAnimation(); gm.OpenChest(); WaitForKey(); break;
                    case "2": ShowInventory(gm.PlayerInventory); WaitForKey(); break;
                    case "3": ShowDropChances(gm.GameLootSystem.Table); WaitForKey(); break;
                    case "4": ShowStats(gm); WaitForKey(); break;
                    case "5": isRunning = false; break;
                    default: Console.WriteLine("Невірний вибір."); Thread.Sleep(1000); break;
                }
            }
        }

        private static void ShowOpeningAnimation()
        {
            Console.WriteLine("\nСкриня скрипить і відкривається...");
            for (int i = 0; i <= 10; i++)
            {
                Console.Write("\r[" + new string('#', i) + new string(' ', 10 - i) + "]");
                Thread.Sleep(100);
            }
            Console.WriteLine("\n");
        }

        public static void ShowLootChoice(GameManager gm, Item item)
        {
            Console.WriteLine("\nЩо будете робити?");
            Console.WriteLine("1 - Забрати предмет");
            Console.WriteLine("2 - Залишити");
            
            Console.Write("> ");
            string choice = Console.ReadLine();

            if (choice == "1")
            {
                if (gm.PlayerInventory.TryAddItem(item))
                    Console.WriteLine("Ви поклали предмет у рюкзак.");
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Рюкзак переповнений! (Вага: {gm.PlayerInventory.CurrentWeight}/{gm.PlayerInventory.MaxWeight} кг)");
                    Console.ResetColor();
                }
            }
            else Console.WriteLine("Ви залишили предмет вкриватися пилом.");
        }

        private static void ShowInventory(Inventory inv)
        {
            Console.Clear();
            Console.WriteLine("=== ВАШ РЮКЗАК ===");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"Золото: {inv.Gold} монет");
            Console.ResetColor();
            Console.WriteLine($"Вага: {inv.CurrentWeight} / {inv.MaxWeight} кг\n");

            if (inv.Items.Count == 0) Console.WriteLine("Тут поки що порожньо.");
            else foreach (var item in inv.Items) PrintColored($"- {item.Name} ({item.PhysicalWeight} кг)", item.Rarity);
        }

        private static void ShowDropChances(LootTable table)
        {
            Console.Clear();
            Console.WriteLine("=== АНАЛІЗАТОР ЙМОВІРНОСТЕЙ ===");
            int total = table.GetTotalWeight();
            foreach (var entry in table.GetEntries())
            {
                double percentage = Math.Round((double)entry.DropWeight / total * 100, 1);
                PrintColored($"{entry.Name} | Вага: {entry.DropWeight} | Шанс: {percentage}%", entry.Rarity);
            }
        }

        private static void ShowStats(GameManager gm)
        {
            Console.Clear();
            Console.WriteLine("=== СТАТИСТИКА ПРИГОД ===");
            Console.WriteLine($"Відкрито скринь: {gm.ChestsOpened}\n");
            Console.WriteLine("Знайдено:");
            foreach (var stat in gm.ItemsFoundStats) Console.WriteLine($"- {stat.Key}: {stat.Value} разів");
        }

        public static void PrintColored(string text, Rarity rarity)
        {
            switch (rarity)
            {
                case Rarity.Common: Console.ForegroundColor = ConsoleColor.White; break;
                case Rarity.Uncommon: Console.ForegroundColor = ConsoleColor.Green; break;
                case Rarity.Rare: Console.ForegroundColor = ConsoleColor.Blue; break;
                case Rarity.Epic: Console.ForegroundColor = ConsoleColor.Magenta; break;
                case Rarity.Legendary: Console.ForegroundColor = ConsoleColor.Yellow; break;
                case Rarity.Danger: Console.ForegroundColor = ConsoleColor.Red; break;
            }
            Console.WriteLine(text);
            Console.ResetColor();
        }

        private static void WaitForKey()
        {
            Console.WriteLine("\n[Натисніть Enter, щоб продовжити]");
            Console.ReadLine();
        }
    }
}