using System;
using System.Numerics;

namespace LabKit.Visuals
{
    public enum ParticleEffectType
    {
        Sparks,
        Smoke,
        Fire,
        ToxicGas,
        BloodSplatter,
        PortalGlow,
        EmpShockwave,
        DistortionWave,
        BeaconBeam
    }

    public class ParticleDescriptor
    {
        public string EffectId { get; }
        public ParticleEffectType EffectType { get; }
        public Vector3 WorldPosition { get; set; }
        public Vector3 Velocity { get; set; }
        public float Scale { get; set; }
        public string ColorHex { get; set; }
        public float DurationSeconds { get; set; }
        public bool IsLooping { get; set; }
        public string? AttachedTargetId { get; set; }

        public ParticleDescriptor(
            string effectId,
            ParticleEffectType effectType,
            Vector3 worldPosition,
            float scale = 1.0f,
            string colorHex = "#FFFFFF",
            float durationSeconds = 3.0f,
            bool isLooping = false)
        {
            EffectId = effectId;
            EffectType = effectType;
            WorldPosition = worldPosition;
            Scale = scale;
            ColorHex = colorHex;
            DurationSeconds = durationSeconds;
            IsLooping = isLooping;
            Velocity = Vector3.Zero;
        }

        public static ParticleDescriptor CreateToxicGas(string id, Vector3 position, float radius = 5f, float duration = 10f)
        {
            return new ParticleDescriptor(id, ParticleEffectType.ToxicGas, position, scale: radius, colorHex: "#00FF44", durationSeconds: duration, isLooping: true);
        }

        public static ParticleDescriptor CreateEmpBurst(string id, Vector3 position, float scale = 8f)
        {
            return new ParticleDescriptor(id, ParticleEffectType.EmpShockwave, position, scale: scale, colorHex: "#00CCFF", durationSeconds: 1.5f, isLooping: false);
        }

        public static ParticleDescriptor CreateSparks(string id, Vector3 position, float duration = 2f)
        {
            return new ParticleDescriptor(id, ParticleEffectType.Sparks, position, scale: 1f, colorHex: "#FFCC00", durationSeconds: duration, isLooping: false);
        }

        public static ParticleDescriptor AttachedToPlayer(string id, ParticleEffectType type, string playerId, string colorHex = "#FFFFFF", float duration = 5f)
        {
            var p = new ParticleDescriptor(id, type, Vector3.Zero, 1f, colorHex, duration, false);
            p.AttachedTargetId = playerId;
            return p;
        }
    }
}
