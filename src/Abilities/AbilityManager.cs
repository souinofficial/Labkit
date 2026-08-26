using System;
using System.Collections.Concurrent;
using System.Collections.Generic;

namespace LabKit.Abilities
{
    public class AbilityManager
    {
        private static AbilityManager? _instance;
        public static AbilityManager Instance => _instance ??= new AbilityManager();

        private readonly ConcurrentDictionary<string, ConcurrentDictionary<string, PlayerAbilityState>> _playerAbilities = new();

        public event Action<string, AbilityDescriptor>? OnAbilityActivated;

        public void GrantAbility(string playerId, AbilityDescriptor descriptor)
        {
            var dict = _playerAbilities.GetOrAdd(playerId, _ => new ConcurrentDictionary<string, PlayerAbilityState>());
            dict[descriptor.AbilityId] = new PlayerAbilityState(descriptor);
        }

        public bool RevokeAbility(string playerId, string abilityId)
        {
            if (_playerAbilities.TryGetValue(playerId, out var dict))
            {
                return dict.TryRemove(abilityId, out _);
            }
            return false;
        }

        public bool TryActivate(string playerId, string abilityId, out float remainingCooldown)
        {
            remainingCooldown = 0f;

            if (!_playerAbilities.TryGetValue(playerId, out var dict) || !dict.TryGetValue(abilityId, out var state))
            {
                return false;
            }

            state.UpdateCooldownTick();

            if (!state.CanUse)
            {
                remainingCooldown = state.RemainingCooldownSeconds;
                return false;
            }

            if (state.CurrentCharges == state.Descriptor.MaxCharges)
            {
                state.NextChargeReadyUtc = DateTime.UtcNow.AddSeconds(state.Descriptor.CooldownSeconds);
            }

            state.CurrentCharges--;
            if (state.Descriptor.DurationSeconds > 0)
            {
                state.ActiveUntilUtc = DateTime.UtcNow.AddSeconds(state.Descriptor.DurationSeconds);
            }

            OnAbilityActivated?.Invoke(playerId, state.Descriptor);
            return true;
        }

        public bool IsAbilityActive(string playerId, string abilityId)
        {
            if (_playerAbilities.TryGetValue(playerId, out var dict) && dict.TryGetValue(abilityId, out var state))
            {
                return state.IsActive;
            }
            return false;
        }

        public PlayerAbilityState? GetAbilityState(string playerId, string abilityId)
        {
            if (_playerAbilities.TryGetValue(playerId, out var dict) && dict.TryGetValue(abilityId, out var state))
            {
                state.UpdateCooldownTick();
                return state;
            }
            return null;
        }

        public void ClearPlayer(string playerId)
        {
            _playerAbilities.TryRemove(playerId, out _);
        }

        public void ClearAll()
        {
            _playerAbilities.Clear();
        }
    }
}
