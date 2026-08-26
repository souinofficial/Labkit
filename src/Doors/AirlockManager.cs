using System;
using System.Collections.Concurrent;
using System.Collections.Generic;

namespace LabKit.Doors
{
    public class AirlockPair
    {
        public string DoorA { get; set; }
        public string DoorB { get; set; }
        public bool IsActive { get; set; } = true;

        public AirlockPair(string doorA, string doorB)
        {
            DoorA = doorA;
            DoorB = doorB;
        }

        public string? GetOppositeDoor(string doorId)
        {
            if (string.Equals(DoorA, doorId, StringComparison.OrdinalIgnoreCase)) return DoorB;
            if (string.Equals(DoorB, doorId, StringComparison.OrdinalIgnoreCase)) return DoorA;
            return null;
        }
    }

    public class AirlockManager
    {
        private static AirlockManager? _instance;
        public static AirlockManager Instance => _instance ??= new AirlockManager();

        private readonly ConcurrentDictionary<string, AirlockPair> _airlocks = new();

        public void RegisterAirlock(string airlockId, string doorA, string doorB)
        {
            _airlocks[airlockId] = new AirlockPair(doorA, doorB);
        }

        public bool TryGetAirlockForDoor(string doorId, out AirlockPair? airlock, out string? oppositeDoorId)
        {
            foreach (var pair in _airlocks.Values)
            {
                if (!pair.IsActive) continue;
                string? opp = pair.GetOppositeDoor(doorId);
                if (opp != null)
                {
                    airlock = pair;
                    oppositeDoorId = opp;
                    return true;
                }
            }

            airlock = null;
            oppositeDoorId = null;
            return false;
        }

        public void RemoveAirlock(string airlockId)
        {
            _airlocks.TryRemove(airlockId, out _);
        }
    }
}
