using System;
using System.Collections.Concurrent;

namespace LabKit.Timing
{
    public static class ThrottleManager
    {
        private static readonly ConcurrentDictionary<string, long> _cooldowns = new();

        public static bool Throttle(string entityId, string actionKey, int milliseconds)
        {
            string key = $"{entityId}:{actionKey}";
            long nowTicks = DateTime.UtcNow.Ticks;
            long cooldownTicks = TimeSpan.FromMilliseconds(milliseconds).Ticks;

            bool allowed = false;

            _cooldowns.AddOrUpdate(
                key,
                _ =>
                {
                    allowed = true;
                    return nowTicks + cooldownTicks;
                },
                (_, nextAllowed) =>
                {
                    if (nowTicks >= nextAllowed)
                    {
                        allowed = true;
                        return nowTicks + cooldownTicks;
                    }
                    allowed = false;
                    return nextAllowed;
                });

            return allowed;
        }

        public static double GetRemainingMilliseconds(string entityId, string actionKey)
        {
            string key = $"{entityId}:{actionKey}";
            if (_cooldowns.TryGetValue(key, out long nextAllowed))
            {
                long diff = nextAllowed - DateTime.UtcNow.Ticks;
                if (diff > 0)
                {
                    return TimeSpan.FromTicks(diff).TotalMilliseconds;
                }
            }
            return 0.0;
        }

        public static void Reset(string entityId, string actionKey)
        {
            _cooldowns.TryRemove($"{entityId}:{actionKey}", out _);
        }
    }
}
