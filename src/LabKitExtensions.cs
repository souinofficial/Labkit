using System;
using System.Collections.Generic;
using System.Numerics;
using LabKit.Access;
using LabKit.Doors;
using LabKit.Effects;
using LabKit.Loot;
using LabKit.Placeholders;
using LabKit.Timing;
using LabKit.UI;
using LabKit.World;

namespace LabKit
{
    public static class LabKitExtensions
    {
        public static string FormatPlaceholders(this string template, object? parameters = null)
        {
            if (parameters == null)
            {
                return PlaceholderFormatter.Format(template);
            }

            var dict = new Dictionary<string, object?>();
            foreach (var prop in parameters.GetType().GetProperties())
            {
                dict[prop.Name] = prop.GetValue(parameters);
            }

            return PlaceholderFormatter.Format(template, dict);
        }

        public static bool ThrottleAction(this string entityId, string actionKey, int milliseconds)
        {
            return ThrottleManager.Throttle(entityId, actionKey, milliseconds);
        }

        public static T RollWeighted<T>(this IEnumerable<(T item, float weight)> source)
        {
            var list = new WeightedList<T>();
            foreach (var (item, weight) in source)
            {
                list.Add(item, weight);
            }
            return list.Roll();
        }

        public static Vector3 TransformRoomOffset(this Vector3 localOffset, Vector3 roomWorldPos, float roomYawDegrees)
        {
            return RoomTransformer.LocalToWorld(roomWorldPos, roomYawDegrees, localOffset);
        }

        public static CustomStatusEffect ApplyStatusEffect(
            this string playerId,
            string effectId,
            TimeSpan duration,
            byte intensity = 1,
            Action<CustomStatusEffect>? onTick = null,
            Action<CustomStatusEffect>? onExpired = null)
        {
            return StatusEffectManager.Instance.ApplyEffect(playerId, effectId, duration, intensity, onTick, onExpired);
        }

        public static bool HasAccess(this KeycardPermissions playerPerms, KeycardPermissions required)
        {
            return AccessPermissionResolver.HasPermission(playerPerms, required);
        }
    }
}
