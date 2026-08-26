using System;
using System.Collections.Concurrent;
using System.Collections.Generic;

namespace LabKit.Provider
{
    public class LabKitProviderRegistry<TKey, TValue> : ILabKitProvider<TKey, TValue>
        where TKey : notnull
    {
        private readonly ConcurrentDictionary<TKey, TValue> _registry = new();

        public void Register(TKey key, TValue value)
        {
            _registry[key] = value;
        }

        public bool Unregister(TKey key)
        {
            return _registry.TryRemove(key, out _);
        }

        public bool TryGet(TKey key, out TValue? value)
        {
            return _registry.TryGetValue(key, out value);
        }

        public IEnumerable<KeyValuePair<TKey, TValue>> GetAll()
        {
            return _registry;
        }

        public void Clear()
        {
            _registry.Clear();
        }
    }
}
