using System;
using System.Numerics;

namespace LabKit.Visuals
{
    public class PrimitiveEffectDescriptor
    {
        public enum ShapeType
        {
            Sphere,
            Cube,
            Cylinder,
            Capsule,
            Plane
        }

        public string Id { get; set; } = Guid.NewGuid().ToString("N");
        public ShapeType Shape { get; set; } = ShapeType.Sphere;
        public Vector3 Position { get; set; }
        public Vector3 Scale { get; set; } = Vector3.One;
        public string ColorHex { get; set; } = "#FF0000";
        public float Alpha { get; set; } = 0.5f;
        public float DurationSeconds { get; set; } = 5f;
        public bool HasCollision { get; set; } = false;

        public static PrimitiveEffectDescriptor CreateDome(Vector3 center, float radius, string colorHex = "#00FFCC", float duration = 10f)
        {
            return new PrimitiveEffectDescriptor
            {
                Shape = ShapeType.Sphere,
                Position = center,
                Scale = new Vector3(radius * 2, radius * 2, radius * 2),
                ColorHex = colorHex,
                Alpha = 0.35f,
                DurationSeconds = duration,
                HasCollision = false
            };
        }

        public static PrimitiveEffectDescriptor CreateBeacon(Vector3 position, string colorHex = "#FFD700", float height = 20f, float duration = 15f)
        {
            return new PrimitiveEffectDescriptor
            {
                Shape = ShapeType.Cylinder,
                Position = position + new Vector3(0, height / 2f, 0),
                Scale = new Vector3(0.2f, height / 2f, 0.2f),
                ColorHex = colorHex,
                Alpha = 0.7f,
                DurationSeconds = duration,
                HasCollision = false
            };
        }
    }
}
