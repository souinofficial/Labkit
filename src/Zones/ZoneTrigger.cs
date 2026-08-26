using System;
using System.Numerics;

namespace LabKit.Zones
{
    public enum ZoneShapeType
    {
        Sphere,
        Box
    }

    public class ZoneTrigger
    {
        public string ZoneId { get; }
        public string Name { get; set; }
        public Vector3 Center { get; set; }
        public ZoneShapeType ShapeType { get; }
        public float Radius { get; set; }
        public Vector3 BoxExtents { get; set; }
        public object? Tag { get; set; }

        public event Action<string, ZoneTrigger>? OnPlayerEnter;
        public event Action<string, ZoneTrigger>? OnPlayerExit;

        public ZoneTrigger(string zoneId, string name, Vector3 center, float radius)
        {
            ZoneId = zoneId;
            Name = name;
            Center = center;
            ShapeType = ZoneShapeType.Sphere;
            Radius = radius;
            BoxExtents = new Vector3(radius, radius, radius);
        }

        public ZoneTrigger(string zoneId, string name, Vector3 center, Vector3 size)
        {
            ZoneId = zoneId;
            Name = name;
            Center = center;
            ShapeType = ZoneShapeType.Box;
            BoxExtents = size / 2f;
            Radius = BoxExtents.Length();
        }

        public bool Contains(Vector3 point)
        {
            if (ShapeType == ZoneShapeType.Sphere)
            {
                return Vector3.DistanceSquared(Center, point) <= (Radius * Radius);
            }

            Vector3 min = Center - BoxExtents;
            Vector3 max = Center + BoxExtents;

            return point.X >= min.X && point.X <= max.X &&
                   point.Y >= min.Y && point.Y <= max.Y &&
                   point.Z >= min.Z && point.Z <= max.Z;
        }

        internal void TriggerEnter(string playerId) => OnPlayerEnter?.Invoke(playerId, this);
        internal void TriggerExit(string playerId) => OnPlayerExit?.Invoke(playerId, this);
    }
}
