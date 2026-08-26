using System;
using System.Collections.Concurrent;
using System.Numerics;
using System.Text;

namespace LabKit.Radio
{
    public class RadioTransmission
    {
        public string SenderId { get; }
        public string SenderName { get; }
        public float Frequency { get; }
        public string OriginalMessage { get; }
        public Vector3 SenderPosition { get; }

        public RadioTransmission(string senderId, string senderName, float frequency, string message, Vector3 senderPosition)
        {
            SenderId = senderId;
            SenderName = senderName;
            Frequency = (float)Math.Round(frequency, 1);
            OriginalMessage = message;
            SenderPosition = senderPosition;
        }
    }

    public class RadioManager
    {
        private static RadioManager? _instance;
        public static RadioManager Instance => _instance ??= new RadioManager();

        private readonly ConcurrentDictionary<float, RadioChannel> _channels = new();
        private readonly ConcurrentDictionary<string, float> _playerTunedFrequencies = new();
        private readonly Random _rng = new Random();
        private static readonly char[] _staticNoiseChars = { '*', '#', '%', '.', '~', '?' };

        public void RegisterChannel(RadioChannel channel)
        {
            _channels[channel.Frequency] = channel;
        }

        public void TunePlayer(string playerId, float frequency)
        {
            _playerTunedFrequencies[playerId] = (float)Math.Round(frequency, 1);
        }

        public float? GetPlayerFrequency(string playerId)
        {
            return _playerTunedFrequencies.TryGetValue(playerId, out float freq) ? freq : null;
        }

        public string ProcessTransmissionForReceiver(
            RadioTransmission transmission,
            Vector3 receiverPosition,
            string? receiverEncryptionKey = null)
        {
            _channels.TryGetValue(transmission.Frequency, out var channel);

            if (channel != null && channel.IsEncrypted && !channel.CanAccess(receiverEncryptionKey))
            {
                return GarbleText(transmission.OriginalMessage, 1.0f);
            }

            float maxRange = channel?.MaxRange ?? 150f;
            float distance = Vector3.Distance(transmission.SenderPosition, receiverPosition);

            if (distance > maxRange)
            {
                return string.Empty;
            }

            float signalLossRatio = Math.Max(0f, Math.Min(1f, distance / maxRange));

            if (signalLossRatio < 0.35f)
            {
                return transmission.OriginalMessage;
            }

            float corruptionChance = (signalLossRatio - 0.35f) / 0.65f;
            return GarbleText(transmission.OriginalMessage, corruptionChance);
        }

        public string GarbleText(string input, float corruptionRatio)
        {
            if (string.IsNullOrEmpty(input) || corruptionRatio <= 0f) return input;
            if (corruptionRatio >= 1f)
            {
                var scrambled = new StringBuilder(input.Length);
                lock (_rng)
                {
                    for (int i = 0; i < input.Length; i++)
                    {
                        scrambled.Append(char.IsWhiteSpace(input[i]) ? ' ' : _staticNoiseChars[_rng.Next(_staticNoiseChars.Length)]);
                    }
                }
                return scrambled.ToString();
            }

            var sb = new StringBuilder(input.Length);
            lock (_rng)
            {
                foreach (char c in input)
                {
                    if (char.IsWhiteSpace(c))
                    {
                        sb.Append(c);
                    }
                    else if (_rng.NextDouble() < corruptionRatio)
                    {
                        sb.Append(_staticNoiseChars[_rng.Next(_staticNoiseChars.Length)]);
                    }
                    else
                    {
                        sb.Append(c);
                    }
                }
            }

            return sb.ToString();
        }
    }
}
