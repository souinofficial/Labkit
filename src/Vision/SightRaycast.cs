using System;
using System.Collections.Generic;
using System.Numerics;

namespace LabKit.Vision
{
    public static class SightRaycast
    {
        public static float CalculateAngleTo(Vector3 originPos, Vector3 forwardVector, Vector3 targetPos)
        {
            Vector3 toTarget = targetPos - originPos;
            if (toTarget.LengthSquared() < 0.0001f) return 0f;

            Vector3 normalizedToTarget = Vector3.Normalize(toTarget);
            Vector3 normalizedForward = Vector3.Normalize(forwardVector);

            float dot = Vector3.Dot(normalizedForward, normalizedToTarget);
            dot = Math.Clamp(dot, -1.0f, 1.0f);

            return (float)(Math.Acos(dot) * (180.0 / Math.PI));
        }

        public static bool IsInFov(Vector3 originPos, Vector3 forwardVector, Vector3 targetPos, float maxDistance = 30f, float maxAngleDegrees = 45f)
        {
            float distSq = Vector3.DistanceSquared(originPos, targetPos);
            if (distSq > maxDistance * maxDistance)
                return false;

            float angle = CalculateAngleTo(originPos, forwardVector, targetPos);
            return angle <= maxAngleDegrees;
        }

        public static T? FindBestTargetInCrosshair<T>(
            Vector3 originPos,
            Vector3 forwardVector,
            IEnumerable<T> candidates,
            Func<T, Vector3> positionSelector,
            float maxDistance = 30f,
            float maxAngleDegrees = 30f) where T : class
        {
            T? bestTarget = null;
            float smallestAngle = float.MaxValue;

            foreach (var candidate in candidates)
            {
                var targetPos = positionSelector(candidate);
                float distSq = Vector3.DistanceSquared(originPos, targetPos);
                if (distSq > maxDistance * maxDistance) continue;

                float angle = CalculateAngleTo(originPos, forwardVector, targetPos);
                if (angle <= maxAngleDegrees && angle < smallestAngle)
                {
                    smallestAngle = angle;
                    bestTarget = candidate;
                }
            }

            return bestTarget;
        }
    }
}
