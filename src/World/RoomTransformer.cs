using System;
using System.Numerics;

namespace LabKit.World
{
    public static class RoomTransformer
    {
        public static Vector3 LocalToWorld(Vector3 roomWorldPos, float roomRotationYDegrees, Vector3 localOffset)
        {
            Vector3 rotatedOffset = RotateY(localOffset, roomRotationYDegrees);
            return roomWorldPos + rotatedOffset;
        }

        public static Vector3 WorldToLocal(Vector3 roomWorldPos, float roomRotationYDegrees, Vector3 worldPos)
        {
            Vector3 worldDiff = worldPos - roomWorldPos;
            return RotateY(worldDiff, -roomRotationYDegrees);
        }

        public static Vector3 RotateY(Vector3 vector, float degrees)
        {
            double radians = degrees * (Math.PI / 180.0);
            float cos = (float)Math.Cos(radians);
            float sin = (float)Math.Sin(radians);

            return new Vector3(
                vector.X * cos + vector.Z * sin,
                vector.Y,
                -vector.X * sin + vector.Z * cos
            );
        }
    }
}
