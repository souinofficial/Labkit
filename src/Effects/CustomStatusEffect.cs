using System;

namespace LabKit.Effects
{
    public class CustomStatusEffect
    {
        public string EffectId { get; }
        public string PlayerId { get; }
        public byte Intensity { get; set; } = 1;
        public DateTime StartedAtUtc { get; }
        public DateTime ExpiresAtUtc { get; set; }
        public TimeSpan TickInterval { get; set; }
        public DateTime NextTickUtc { get; set; }

        public Action<CustomStatusEffect>? OnTick { get; set; }
        public Action<CustomStatusEffect>? OnExpired { get; set; }

        public bool IsExpired => DateTime.UtcNow >= ExpiresAtUtc;

        public CustomStatusEffect(string effectId, string playerId, TimeSpan duration, byte intensity = 1, TimeSpan? tickInterval = null)
        {
            EffectId = effectId;
            PlayerId = playerId;
            Intensity = intensity;
            StartedAtUtc = DateTime.UtcNow;
            ExpiresAtUtc = StartedAtUtc + duration;
            TickInterval = tickInterval ?? TimeSpan.FromSeconds(1);
            NextTickUtc = StartedAtUtc + TickInterval;
        }

        public void CheckTick()
        {
            if (DateTime.UtcNow >= NextTickUtc && !IsExpired)
            {
                OnTick?.Invoke(this);
                NextTickUtc = DateTime.UtcNow + TickInterval;
            }
        }
    }
}
