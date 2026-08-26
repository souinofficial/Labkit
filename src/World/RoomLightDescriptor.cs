using System;
using System.Numerics;

namespace LabKit.World
{
    public enum RoomPrimitiveType
    {
        Cube,
        Sphere,
        Cylinder,
        Capsule,
        Quad
    }

    public class RoomPropDescriptor
    {
        public string PropId { get; }
        public RoomPrimitiveType PrimitiveType { get; set; }
        public Vector3 LocalOffset { get; set; }
        public Vector3 LocalRotationEuler { get; set; }
        public Vector3 Scale { get; set; }
        public string ColorHex { get; set; }

        public RoomPropDescriptor(
            string propId,
            RoomPrimitiveType primitiveType,
            Vector3 localOffset,
            Vector3 scale,
            string colorHex = "#FFFFFF",
            Vector3? localRotationEuler = null)
        {
            PropId = propId;
            PrimitiveType = primitiveType;
            LocalOffset = localOffset;
            Scale = scale;
            ColorHex = colorHex;
            LocalRotationEuler = localRotationEuler ?? Vector3.Zero;
        }

        public Vector3 CalculateWorldPosition(Vector3 roomCenter, float roomRotationY)
        {
            return RoomTransformer.LocalToWorld(roomCenter, roomRotationY, LocalOffset);
        }
    }

    public class RoomLightDescriptor
    {
        public string ColorHex { get; set; }
        public bool IsBlackout { get; set; }
        public float FlickerIntervalSeconds { get; set; }

        public RoomLightDescriptor(string colorHex = "#FFFFFF", bool isBlackout = false, float flickerIntervalSeconds = 0f)
        {
            ColorHex = colorHex;
            IsBlackout = isBlackout;
            FlickerIntervalSeconds = flickerIntervalSeconds;
        }

        public static RoomLightDescriptor EmergencyRed() => new("#FF1111", false, 0.5f);
        public static RoomLightDescriptor HazmatYellow() => new("#FFEE00", false);
        public static RoomLightDescriptor Blackout() => new("#000000", true);
        public static RoomLightDescriptor AnomalyPurple() => new("#AA00FF", false, 0.2f);
    }
}
