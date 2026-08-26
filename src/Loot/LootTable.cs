using System;
using System.Collections.Generic;

namespace LabKit.Loot
{
    public class LootTable<T>
    {
        public string Name { get; set; }
        public List<T> GuaranteedDrops { get; } = new();
        public WeightedList<T> RandomPool { get; } = new();

        public LootTable(string name = "DefaultLootTable")
        {
            Name = name;
        }

        public LootTable<T> AddGuaranteed(T item)
        {
            GuaranteedDrops.Add(item);
            return this;
        }

        public LootTable<T> AddWeighted(T item, float weight)
        {
            RandomPool.Add(item, weight);
            return this;
        }

        public List<T> RollLoot(int randomRollsCount = 1)
        {
            var results = new List<T>(GuaranteedDrops);

            if (RandomPool.Count > 0 && randomRollsCount > 0)
            {
                results.AddRange(RandomPool.RollMultiple(randomRollsCount));
            }

            return results;
        }
    }
}
