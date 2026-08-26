using System;
using System.Numerics;

namespace LabKit.SpatialAudio
{
    public enum SpeakerAttachMode
    {
        World,
        Player,
        Dummy
    }

    public class SpatialAudioDescriptor
    {
        public string DescriptorId { get; }
        public string AudioClipPath { get; set; }
        public Vector3 WorldPosition { get; set; }
        public SpeakerAttachMode AttachMode { get; set; }
        public string? AttachTargetId { get; set; }
        public float Volume { get; set; } = 1.0f;
        public float MinDistance { get; set; } = 1f;
        public float MaxDistance { get; set; } = 30f;
        public bool Loop { get; set; } = false;
        public bool Is3D { get; set; } = true;
        public float DurationSeconds { get; set; } = -1f;

        public SpatialAudioDescriptor(
            string descriptorId,
            string audioClipPath,
            Vector3 worldPosition,
            float maxDistance = 30f,
            float volume = 1.0f,
            bool loop = false,
            float durationSeconds = -1f)
        {
            DescriptorId = descriptorId;
            AudioClipPath = audioClipPath;
            WorldPosition = worldPosition;
            MaxDistance = maxDistance;
            Volume = volume;
            Loop = loop;
            DurationSeconds = durationSeconds;
            AttachMode = SpeakerAttachMode.World;
        }

        public static SpatialAudioDescriptor AttachedToPlayer(
            string descriptorId,
            string audioClipPath,
            string playerId,
            float maxDistance = 20f,
            float volume = 1.0f,
            float durationSeconds = -1f)
        {
            return new SpatialAudioDescriptor(descriptorId, audioClipPath, Vector3.Zero, maxDistance, volume, false, durationSeconds)
            {
                AttachMode = SpeakerAttachMode.Player,
                AttachTargetId = playerId
            };
        }

        public static SpatialAudioDescriptor AttachedToDummy(
            string descriptorId,
            string audioClipPath,
            string dummyId,
            float maxDistance = 25f,
            float volume = 1.0f,
            bool loop = false)
        {
            return new SpatialAudioDescriptor(descriptorId, audioClipPath, Vector3.Zero, maxDistance, volume, loop)
            {
                AttachMode = SpeakerAttachMode.Dummy,
                AttachTargetId = dummyId
            };
        }
    }
}
