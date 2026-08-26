using System;
using System.Collections.Concurrent;
using System.Threading;
using LabKit.Timing;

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

        private readonly ConcurrentDictionary<string, (LockReason Reason, DateTime? ExpireAtUtc, CancellationTokenSource? Cts)> _lockedDoors = new();

        public event Action<string, LockReason>? OnDoorLocked;
        public event Action<string>? OnDoorUnlocked;

        public void LockDoor(string doorId, LockReason reason, float? durationSeconds = null)
        {
            if (_lockedDoors.TryRemove(doorId, out var existing))
            {
                existing.Cts?.Cancel();
                existing.Cts?.Dispose();
            }

            CancellationTokenSource? cts = null;

            DateTime? expireAt = null;
            if (durationSeconds.HasValue && durationSeconds.Value > 0)
            {
                expireAt = DateTime.UtcNow.AddSeconds(durationSeconds.Value);
                cts = SafeTimer.Delay(TimeSpan.FromSeconds(durationSeconds.Value), () => UnlockDoor(doorId));
            }

            _lockedDoors[doorId] = (reason, expireAt, cts);
            OnDoorLocked?.Invoke(doorId, reason);
        }

        public bool UnlockDoor(string doorId)
        {
            if (_lockedDoors.TryRemove(doorId, out var state))
            {
                state.Cts?.Cancel();
                state.Cts?.Dispose();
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
                    UnlockDoor(doorId);
                    reason = null;
                    return false;
                }

                reason = state.Reason;
                return true;
            }

            reason = null;
            return false;
        }
    }
}
