using System;
using System.Collections.Generic;
using System.Numerics;

namespace LabKit.Explosions
{
    public class ExplosionResult
    {
        public string EntityId { get; set; }
        public float Distance { get; set; }
        public float DamageCalculated { get; set; }
        public float ConcussionDurationSeconds { get; set; }
        public Vector3 KnockbackVelocity { get; set; }

        public ExplosionResult(string entityId, float distance, float damage, float concussion, Vector3 knockback)
        {
            EntityId = entityId;
            Distance = distance;
            DamageCalculated = damage;
            ConcussionDurationSeconds = concussion;
            KnockbackVelocity = knockback;
        }
    }

    public static class ExplosionSimulator
    {
        public static List<ExplosionResult> CalculateExplosion<T>(
            Vector3 explosionEpicenter,
            float maxRadius,
            float maxDamage,
            IEnumerable<T> entities,
            Func<T, Vector3> positionSelector,
            Func<T, string> idSelector,
            float knockbackForce = 15f)
        {
            var results = new List<ExplosionResult>();

            foreach (var entity in entities)
            {
                var pos = positionSelector(entity);
                float dist = Vector3.Distance(explosionEpicenter, pos);

                if (dist > maxRadius) continue;

                float falloffRatio = 1.0f - (dist / maxRadius);
                float damage = maxDamage * (float)Math.Pow(falloffRatio, 1.5);
                float concussion = dist < (maxRadius * 0.6f) ? (5f * falloffRatio) : 0f;

                Vector3 dir = dist > 0.01f ? Vector3.Normalize(pos - explosionEpicenter) : Vector3.UnitY;
                Vector3 knockback = dir * (knockbackForce * falloffRatio);

                results.Add(new ExplosionResult(idSelector(entity), dist, damage, concussion, knockback));
            }

            return results;
        }
    }
}
