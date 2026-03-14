using Xunit;
using LootGame.Models;
using LootGame.Core;
using System.Collections.Generic;

namespace LootGame.Tests
{
    public class InventoryTests
    {
        [Fact]
        public void TryAddItem_ShouldReturnTrue_WhenUnderMaxWeight()
        {
            var inventory = new Inventory();
            var item = new Item("Легкий меч", 10.0, Rarity.Common);
            bool result = inventory.TryAddItem(item);
            Assert.True(result);
            Assert.Single(inventory.Items);
        }

        [Fact]
        public void TryAddItem_ShouldReturnFalse_WhenOverMaxWeight()
        {
            var inventory = new Inventory();
            var heavyItem = new Item("Величезна брила", 150.0, Rarity.Common);
            bool result = inventory.TryAddItem(heavyItem);
            Assert.False(result);
            Assert.Empty(inventory.Items);
        }

        [Theory]
        [InlineData(90.0, true)]
        [InlineData(100.0, true)]
        [InlineData(101.0, false)]
        public void TryAddItem_WeightEdgeCases(double weight, bool expected)
        {
            var inventory = new Inventory();
            var item = new Item("Тест", weight, Rarity.Common);
            bool result = inventory.TryAddItem(item);
            Assert.Equal(expected, result);
        }

        [Fact]
        public void CurrentWeight_ShouldBeSumOfItems()
        {
            var inventory = new Inventory();
            inventory.TryAddItem(new Item("A", 10, Rarity.Common));
            inventory.TryAddItem(new Item("B", 20, Rarity.Common));
            Assert.Equal(30, inventory.CurrentWeight);
        }

        [Fact]
        public void Gold_DefaultIsZero()
        {
            var inventory = new Inventory();
            Assert.Equal(0, inventory.Gold);
        }

        [Fact]
        public void Gold_CanBeSet()
        {
            var inventory = new Inventory();
            inventory.Gold = 500;
            Assert.Equal(500, inventory.Gold);
        }
    }

    public class ItemTests
    {
        [Fact]
        public void Item_ConstructorSetsProperties()
        {
            var item = new Item("Меч", 5.5, Rarity.Epic);
            Assert.Equal("Меч", item.Name);
            Assert.Equal(5.5, item.PhysicalWeight);
            Assert.Equal(Rarity.Epic, item.Rarity);
        }
    }

    public class LootTableTests
    {
        [Fact]
        public void AddEntry_ShouldAddLootEntry()
        {
            var table = new LootTable();
            var entry = new LootEntry { Name = "Gold", DropWeight = 10, Rarity = Rarity.Common };
            table.AddEntry(entry);
            Assert.Single(table.GetEntries());
        }

        [Fact]
        public void GetTotalWeight_ShouldSumWeights()
        {
            var table = new LootTable();
            table.AddEntry(new LootEntry { Name = "A", DropWeight = 10, Rarity = Rarity.Common });
            table.AddEntry(new LootEntry { Name = "B", DropWeight = 20, Rarity = Rarity.Common });
            Assert.Equal(30, table.GetTotalWeight());
        }

        [Fact]
        public void GetTotalWeight_EmptyTable_ReturnsZero()
        {
            var table = new LootTable();
            Assert.Equal(0, table.GetTotalWeight());
        }
    }

    public class LootGeneratorTests
    {
        [Fact]
        public void GetInstance_ReturnsSingleton()
        {
            var gen1 = LootGenerator.GetInstance();
            var gen2 = LootGenerator.GetInstance();
            Assert.Same(gen1, gen2);
        }

        [Fact]
        public void Generate_ReturnsNull_WhenTotalWeightZero()
        {
            var table = new LootTable();
            var generator = LootGenerator.GetInstance();
            var result = generator.Generate(table);
            Assert.Null(result);
        }

        [Fact]
        public void Generate_ReturnsEntry_WhenTableHasEntries()
        {
            var table = new LootTable();
            table.AddEntry(new LootEntry { Name = "Gold", DropWeight = 10, Rarity = Rarity.Common });
            var generator = LootGenerator.GetInstance();
            var result = generator.Generate(table);
            Assert.NotNull(result);
        }
    }

    public class GameManagerTests
    {
        [Fact]
        public void Constructor_InitializesProperties()
        {
            var gm = new GameManager();
            Assert.NotNull(gm.PlayerInventory);
            Assert.NotNull(gm.GameLootSystem);
            Assert.NotNull(gm.ItemsFoundStats);
        }

        [Fact]
        public void Start_InitializesLootSystem()
        {
            var gm = new GameManager();
            gm.Start();
            Assert.NotNull(gm.GameLootSystem.Table);
        }

        [Fact]
        public void OpenChest_IncrementsChestsOpened()
        {
            var gm = new GameManager();
            gm.Start();
            int before = gm.ChestsOpened;
            gm.OpenChest();
            Assert.Equal(before + 1, gm.ChestsOpened);
        }

        [Fact]
        public void OpenChest_UpdatesItemsFoundStats()
        {
            var gm = new GameManager();
            gm.Start();
            gm.OpenChest();
            Assert.True(gm.ItemsFoundStats.Count > 0);
        }
    }

    public class RarityTests
    {
        [Theory]
        [InlineData(Rarity.Common)]
        [InlineData(Rarity.Uncommon)]
        [InlineData(Rarity.Rare)]
        [InlineData(Rarity.Epic)]
        [InlineData(Rarity.Legendary)]
        [InlineData(Rarity.Danger)]
        public void Rarity_EnumValues_Valid(Rarity rarity)
        {
            Assert.True(Enum.IsDefined(typeof(Rarity), rarity));
        }
    }

    // Edge cases & error scenarios
    public class EdgeCaseTests
    {
        [Fact]
        public void Inventory_AddNullItem_ShouldThrow()
        {
            var inventory = new Inventory();
            Assert.Throws<ArgumentNullException>(() => inventory.TryAddItem(null));
        }

        [Fact]
        public void LootTable_AddNullEntry_ShouldThrow()
        {
            var table = new LootTable();
            Assert.Throws<ArgumentNullException>(() => table.AddEntry(null));
        }

        [Fact]
        public void Item_EmptyName_ShouldAllow()
        {
            var item = new Item("", 1, Rarity.Common);
            Assert.Equal("", item.Name);
        }
    }
}
