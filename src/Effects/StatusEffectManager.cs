using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;

namespace LabKit.Effects
{
    public class StatusEffectManager
    {
        private static StatusEffectManager? _instance;
        public static StatusEffectManager Instance => _instance ??= new StatusEffectManager();

        private readonly ConcurrentDictionary<string, ConcurrentDictionary<string, CustomStatusEffect>> _effects = new();

        public CustomStatusEffect ApplyEffect(
            string playerId,
            string effectId,
            TimeSpan duration,
            byte intensity = 1,
            Action<CustomStatusEffect>? onTick = null,
            Action<CustomStatusEffect>? onExpired = null,
            TimeSpan? tickInterval = null)
        {
            var dict = _effects.GetOrAdd(playerId, _ => new ConcurrentDictionary<string, CustomStatusEffect>());

            var effect = new CustomStatusEffect(effectId, playerId, duration, intensity, tickInterval)
            {
                OnTick = onTick,
                OnExpired = onExpired
            };

            dict[effectId] = effect;
            return effect;
        }

        public bool HasEffect(string playerId, string effectId)
        {
            if (_effects.TryGetValue(playerId, out var dict))
            {
                return dict.TryGetValue(effectId, out var effect) && !effect.IsExpired;
            }
            return false;
        }

        public bool RemoveEffect(string playerId, string effectId)
        {
            if (_effects.TryGetValue(playerId, out var dict) && dict.TryRemove(effectId, out var effect))
            {
                effect.OnExpired?.Invoke(effect);
                return true;
            }
            return false;
        }

        public void UpdateTick()
        {
            foreach (var (playerId, dict) in _effects)
            {
                foreach (var (effectId, effect) in dict)
                {
                    if (effect.IsExpired)
                    {
                        if (dict.TryRemove(effectId, out var expired))
                        {
                            expired.OnExpired?.Invoke(expired);
                        }
                    }
                    else
                    {
                        effect.CheckTick();
                    }
                }
            }
        }

        public void ClearPlayer(string playerId)
        {
            if (_effects.TryRemove(playerId, out var dict))
            {
                foreach (var effect in dict.Values)
                {
                    effect.OnExpired?.Invoke(effect);
                }
            }
        }
    }
}
