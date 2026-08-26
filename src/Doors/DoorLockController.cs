using System;
using System.Collections.Concurrent;

namespace LabKit.Doors
{
    public class DoorLockController
    {
        private static DoorLockController? _instance;
        public static DoorLockController Instance => _instance ??= new DoorLockController();

        public enum LockReason
        {
            CustomLock,
            Warhead,
            Decontamination,
            Isolation,
            AdminLock
        }

        private readonly ConcurrentDictionary<string, (LockReason Reason, DateTime? ExpireAtUtc)> _lockedDoors = new();

        public event Action<string, LockReason>? OnDoorLocked;
        public event Action<string>? OnDoorUnlocked;

        public void LockDoor(string doorId, LockReason reason, float? durationSeconds = null)
        {
            DateTime? expireAt = durationSeconds.HasValue && durationSeconds.Value > 0
                ? DateTime.UtcNow.AddSeconds(durationSeconds.Value)
                : null;

            _lockedDoors[doorId] = (reason, expireAt);
            OnDoorLocked?.Invoke(doorId, reason);
        }

        public bool UnlockDoor(string doorId)
        {
            if (_lockedDoors.TryRemove(doorId, out _))
            {
                OnDoorUnlocked?.Invoke(doorId);
                return true;
            }
            return false;
        }

        public bool IsDoorLocked(string doorId, out LockReason? reason)
        {
            if (_lockedDoors.TryGetValue(doorId, out var state))
            {
                if (state.ExpireAtUtc.HasValue && DateTime.UtcNow >= state.ExpireAtUtc.Value)
                {
                    _lockedDoors.TryRemove(doorId, out _);
                    OnDoorUnlocked?.Invoke(doorId);
                    reason = null;
                    return false;
                }

                reason = state.Reason;
                return true;
            }

            reason = null;
            return false;
        }

        public void UpdateExpiryTick()
        {
            var now = DateTime.UtcNow;
            foreach (var kvp in _lockedDoors)
            {
                if (kvp.Value.ExpireAtUtc.HasValue && now >= kvp.Value.ExpireAtUtc.Value)
                {
                    if (_lockedDoors.TryRemove(kvp.Key, out _))
                    {
                        OnDoorUnlocked?.Invoke(kvp.Key);
                    }
                }
            }
        }
    }
}
