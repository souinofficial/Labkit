using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

namespace LabKit.Zones
{
    public class ZoneManager
    {
        private static ZoneManager? _instance;
        public static ZoneManager Instance => _instance ??= new ZoneManager();

        private readonly ConcurrentDictionary<string, ZoneTrigger> _zones = new();
        private readonly ConcurrentDictionary<string, HashSet<string>> _playerOccupiedZones = new();

        public event Action<string, ZoneTrigger>? OnPlayerEnterZone;
        public event Action<string, ZoneTrigger>? OnPlayerExitZone;

        public void Register(ZoneTrigger zone)
        {
            _zones[zone.ZoneId] = zone;
        }

        public bool Unregister(string zoneId)
        {
            return _zones.TryRemove(zoneId, out _);
        }

        public void UpdatePlayerPosition(string playerId, Vector3 position)
        {
            var occupied = _playerOccupiedZones.GetOrAdd(playerId, _ => new HashSet<string>());

            var currentInsideIds = new HashSet<string>();

            foreach (var kvp in _zones)
            {
                if (kvp.Value.Contains(position))
                {
                    currentInsideIds.Add(kvp.Key);
                }
            }

            lock (occupied)
            {
                foreach (string zoneId in currentInsideIds)
                {
                    if (occupied.Add(zoneId) && _zones.TryGetValue(zoneId, out var enteredZone))
                    {
                        enteredZone.TriggerEnter(playerId);
                        OnPlayerEnterZone?.Invoke(playerId, enteredZone);
                    }
                }

                var exitedZoneIds = occupied.Where(id => !currentInsideIds.Contains(id)).ToList();
                foreach (string zoneId in exitedZoneIds)
                {
                    occupied.Remove(zoneId);
                    if (_zones.TryGetValue(zoneId, out var exitedZone))
                    {
                        exitedZone.TriggerExit(playerId);
                        OnPlayerExitZone?.Invoke(playerId, exitedZone);
                    }
                }
            }
        }

        public IReadOnlyList<ZoneTrigger> GetZonesForPlayer(string playerId)
        {
            if (!_playerOccupiedZones.TryGetValue(playerId, out var occupied))
            {
                return Array.Empty<ZoneTrigger>();
            }

            lock (occupied)
            {
                return occupied
                    .Select(id => _zones.TryGetValue(id, out var z) ? z : null)
                    .Where(z => z != null)
                    .Select(z => z!)
                    .ToList();
            }
        }

        public void RemovePlayer(string playerId)
        {
            _playerOccupiedZones.TryRemove(playerId, out _);
        }

        public void Clear()
        {
            _zones.Clear();
            _playerOccupiedZones.Clear();
        }
    }
}
