using System;

namespace LabKit.Abilities
{
    public class AbilityDescriptor
    {
        public string AbilityId { get; }
        public string Name { get; set; }
        public float CooldownSeconds { get; set; }
        public float DurationSeconds { get; set; }
        public int MaxCharges { get; set; }
        public string KeyBinding { get; set; }

        public AbilityDescriptor(
            string abilityId,
            string name,
            float cooldownSeconds,
            float durationSeconds = 0f,
            int maxCharges = 1,
            string keyBinding = "")
        {
            AbilityId = abilityId;
            Name = name;
            CooldownSeconds = Math.Max(0.1f, cooldownSeconds);
            DurationSeconds = durationSeconds;
            MaxCharges = Math.Max(1, maxCharges);
            KeyBinding = keyBinding;
        }
    }

    public class PlayerAbilityState
    {
        public AbilityDescriptor Descriptor { get; }
        public int CurrentCharges { get; set; }
        public DateTime NextChargeReadyUtc { get; set; }
        public DateTime ActiveUntilUtc { get; set; }

        public bool IsActive => DateTime.UtcNow < ActiveUntilUtc;
        public bool CanUse => CurrentCharges > 0;

        public float RemainingCooldownSeconds
        {
            get
            {
                if (CurrentCharges >= Descriptor.MaxCharges) return 0f;
                float remaining = (float)(NextChargeReadyUtc - DateTime.UtcNow).TotalSeconds;
                return Math.Max(0f, remaining);
            }
        }

        public PlayerAbilityState(AbilityDescriptor descriptor)
        {
            Descriptor = descriptor;
            CurrentCharges = descriptor.MaxCharges;
            NextChargeReadyUtc = DateTime.UtcNow;
            ActiveUntilUtc = DateTime.MinValue;
        }

        public void UpdateCooldownTick()
        {
            if (CurrentCharges >= Descriptor.MaxCharges) return;

            if (DateTime.UtcNow >= NextChargeReadyUtc)
            {
                CurrentCharges++;
                if (CurrentCharges < Descriptor.MaxCharges)
                {
                    NextChargeReadyUtc = DateTime.UtcNow.AddSeconds(Descriptor.CooldownSeconds);
                }
            }
        }
    }
}
