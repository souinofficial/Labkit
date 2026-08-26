using System;
using System.Collections;
using System.Collections.Generic;

namespace LabKit.Loot
{
    public class WeightedList<T> : IEnumerable<WeightedItem<T>>
    {
        private readonly List<WeightedItem<T>> _items = new();
        private readonly Random _random;
        private float _totalWeight = 0f;

        public int Count => _items.Count;
        public float TotalWeight => _totalWeight;

        public WeightedList()
        {
            _random = new Random();
        }

        public WeightedList(int seed)
        {
            _random = new Random(seed);
        }

        public WeightedList<T> Add(T item, float weight)
        {
            if (weight <= 0f) return this;

            _items.Add(new WeightedItem<T>(item, weight));
            _totalWeight += weight;
            return this;
        }

        public T Roll()
        {
            if (_items.Count == 0)
                throw new InvalidOperationException("Cannot roll from an empty WeightedList.");

            double roll = _random.NextDouble() * _totalWeight;
            double cumulative = 0;

            foreach (var item in _items)
            {
                cumulative += item.Weight;
                if (roll < cumulative)
                {
                    return item.Value;
                }
            }

            return _items[^1].Value;
        }

        public List<T> RollMultiple(int count, bool allowDuplicates = true)
        {
            var results = new List<T>(count);
            if (_items.Count == 0 || count <= 0) return results;

            if (allowDuplicates)
            {
                for (int i = 0; i < count; i++)
                {
                    results.Add(Roll());
                }
            }
            else
            {
                var cloneList = new List<WeightedItem<T>>(_items);
                float currentTotal = _totalWeight;

                for (int i = 0; i < count && cloneList.Count > 0; i++)
                {
                    double roll = _random.NextDouble() * currentTotal;
                    double cumulative = 0;

                    for (int j = 0; j < cloneList.Count; j++)
                    {
                        cumulative += cloneList[j].Weight;
                        if (roll < cumulative)
                        {
                            results.Add(cloneList[j].Value);
                            currentTotal -= cloneList[j].Weight;
                            cloneList.RemoveAt(j);
                            break;
                        }
                    }
                }
            }

            return results;
        }

        public float GetChancePercentage(float weight)
        {
            if (_totalWeight <= 0f) return 0f;
            return (weight / _totalWeight) * 100f;
        }

        public void Clear()
        {
            _items.Clear();
            _totalWeight = 0f;
        }

        public IEnumerator<WeightedItem<T>> GetEnumerator() => _items.GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
