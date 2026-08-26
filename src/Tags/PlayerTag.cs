using System;

namespace LabKit.Tags
{
    public class PlayerTag
    {
        public string TagId { get; }
        public string Text { get; set; }
        public string Color { get; set; }
        public bool Bold { get; set; }
        public bool Italic { get; set; }
        public int Priority { get; set; }
        public DateTime? ExpireAtUtc { get; set; }

        public bool IsExpired => ExpireAtUtc.HasValue && DateTime.UtcNow > ExpireAtUtc.Value;

        public PlayerTag(string tagId, string text, string color = "white", int priority = 0, bool bold = false, bool italic = false)
        {
            TagId = tagId;
            Text = text;
            Color = color;
            Priority = priority;
            Bold = bold;
            Italic = italic;
        }

        public string Render()
        {
            string content = Text;
            if (Bold) content = $"<b>{content}</b>";
            if (Italic) content = $"<i>{content}</i>";
            return $"<color={Color}>{content}</color>";
        }
    }
}
