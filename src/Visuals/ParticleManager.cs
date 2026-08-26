using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

namespace LabKit.Visuals
{
    public class ActiveParticleInstance
    {
        public ParticleDescriptor Descriptor { get; }
        public DateTime SpawnedAtUtc { get; }
        public DateTime ExpireAtUtc { get; }

        public bool IsExpired => !Descriptor.IsLooping && DateTime.UtcNow >= ExpireAtUtc;

        public ActiveParticleInstance(ParticleDescriptor descriptor)
        {
            Descriptor = descriptor;
            SpawnedAtUtc = DateTime.UtcNow;
            ExpireAtUtc = DateTime.UtcNow.AddSeconds(descriptor.DurationSeconds);
        }
    }

    public class ParticleManager
    {
        private static ParticleManager? _instance;
        public static ParticleManager Instance => _instance ??= new ParticleManager();

        private readonly ConcurrentDictionary<string, ActiveParticleInstance> _activeEffects = new();

        public event Action<ParticleDescriptor>? OnParticleSpawned;
        public event Action<string>? OnParticleDestroyed;

        public void Spawn(ParticleDescriptor descriptor)
        {
            var instance = new ActiveParticleInstance(descriptor);
            _activeEffects[descriptor.EffectId] = instance;
            OnParticleSpawned?.Invoke(descriptor);
        }

        public bool Destroy(string effectId)
        {
            if (_activeEffects.TryRemove(effectId, out _))
            {
                OnParticleDestroyed?.Invoke(effectId);
                return true;
            }
            return false;
        }

        public IReadOnlyList<ParticleDescriptor> GetActiveEffectsNearby(Vector3 position, float maxRange = 50f)
        {
            CleanupExpired();

            return _activeEffects.Values
                .Where(inst => !inst.IsExpired && Vector3.Distance(inst.Descriptor.WorldPosition, position) <= maxRange)
                .Select(inst => inst.Descriptor)
                .ToList();
        }

        public void CleanupExpired()
        {
            var now = DateTime.UtcNow;
            foreach (var kvp in _activeEffects)
            {
                if (kvp.Value.IsExpired)
                {
                    _activeEffects.TryRemove(kvp.Key, out _);
                    OnParticleDestroyed?.Invoke(kvp.Key);
                }
            }
        }

        public void Clear()
        {
            _activeEffects.Clear();
        }
    }
}
