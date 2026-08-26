using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Numerics;

namespace LabKit.SpatialAudio
{
    public class SpeakerZone
    {
        public string ZoneId { get; }
        public Vector3 Center { get; set; }
        public float Radius { get; set; }
        public SpatialAudioDescriptor Descriptor { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime? ExpireAtUtc { get; set; }

        public bool IsExpired => ExpireAtUtc.HasValue && DateTime.UtcNow > ExpireAtUtc.Value;

        public SpeakerZone(string zoneId, Vector3 center, float radius, SpatialAudioDescriptor descriptor, float? durationSeconds = null)
        {
            ZoneId = zoneId;
            Center = center;
            Radius = radius;
            Descriptor = descriptor;

            if (durationSeconds.HasValue && durationSeconds.Value > 0)
            {
                ExpireAtUtc = DateTime.UtcNow.AddSeconds(durationSeconds.Value);
            }
        }

        public bool IsPlayerInRange(Vector3 playerPosition)
        {
            return Vector3.DistanceSquared(Center, playerPosition) <= (Radius * Radius);
        }
    }

    public class SpeakerZoneManager
    {
        private static SpeakerZoneManager? _instance;
        public static SpeakerZoneManager Instance => _instance ??= new SpeakerZoneManager();

        private readonly ConcurrentDictionary<string, SpeakerZone> _zones = new();

        public void Register(SpeakerZone zone)
        {
            _zones[zone.ZoneId] = zone;
        }

        public bool Remove(string zoneId)
        {
            return _zones.TryRemove(zoneId, out _);
        }

        public List<SpeakerZone> GetZonesForPlayer(Vector3 playerPosition)
        {
            var result = new List<SpeakerZone>();

            foreach (var kvp in _zones)
            {
                if (kvp.Value.IsExpired)
                {
                    _zones.TryRemove(kvp.Key, out _);
                    continue;
                }

                if (kvp.Value.IsActive && kvp.Value.IsPlayerInRange(playerPosition))
                {
                    result.Add(kvp.Value);
                }
            }

            return result;
        }

        public void Clear()
        {
            _zones.Clear();
        }
    }
}
