using System;

namespace LabKit.Radio
{
    public class RadioChannel
    {
        public float Frequency { get; }
        public string Name { get; set; }
        public bool IsEncrypted { get; set; }
        public string? EncryptionKey { get; set; }
        public float MaxRange { get; set; }

        public RadioChannel(float frequency, string name, float maxRange = 150f, bool isEncrypted = false, string? encryptionKey = null)
        {
            Frequency = (float)Math.Round(frequency, 1);
            Name = name;
            MaxRange = maxRange;
            IsEncrypted = isEncrypted;
            EncryptionKey = encryptionKey;
        }

        public bool CanAccess(string? providedKey)
        {
            if (!IsEncrypted) return true;
            return string.Equals(EncryptionKey, providedKey, StringComparison.Ordinal);
        }
    }
}
