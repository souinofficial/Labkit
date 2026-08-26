using System;

namespace LabKit.Display
{
    public enum DisplayElementAlignment
    {
        Left,
        Center,
        Right
    }

    public enum DisplayElementVerticalAnchor
    {
        Top,
        Middle,
        Bottom
    }

    public class DisplayElement
    {
        public string Id { get; }
        public Func<string, string?> ContentProvider { get; set; }
        public float VerticalOffset { get; set; }
        public float? HorizontalOffset { get; set; }
        public DisplayElementAlignment Alignment { get; set; }
        public DisplayElementVerticalAnchor VerticalAnchor { get; set; }
        public int FontSize { get; set; } = 18;
        public int Priority { get; set; }
        public float LineHeight { get; set; } = 100f;
        public DateTime? ExpireAtUtc { get; set; }
        public Func<string, bool>? Filter { get; set; }

        public bool IsExpired => ExpireAtUtc.HasValue && DateTime.UtcNow > ExpireAtUtc.Value;

        private static string AlignmentToTmp(DisplayElementAlignment a) => a switch
        {
            DisplayElementAlignment.Left => "left",
            DisplayElementAlignment.Right => "right",
            _ => "center"
        };

        public DisplayElement(
            string id,
            Func<string, string?> contentProvider,
            float verticalOffset = 0f,
            DisplayElementAlignment alignment = DisplayElementAlignment.Center,
            int priority = 0,
            float? durationSeconds = null,
            int fontSize = 18)
        {
            Id = id;
            ContentProvider = contentProvider;
            VerticalOffset = verticalOffset;
            Alignment = alignment;
            Priority = priority;
            FontSize = fontSize;

            if (durationSeconds.HasValue && durationSeconds.Value > 0)
            {
                ExpireAtUtc = DateTime.UtcNow.AddSeconds(durationSeconds.Value);
            }
        }

        public string Render(string playerId)
        {
            string? content = ContentProvider(playerId);
            if (string.IsNullOrEmpty(content)) return string.Empty;

            string alignStr = AlignmentToTmp(Alignment);
            string result = $"<line-height={LineHeight:F0}%><align={alignStr}><voffset={VerticalOffset:F0}px><size={FontSize}>";

            if (HorizontalOffset.HasValue)
            {
                result += $"<pos={HorizontalOffset.Value:F0}px>";
            }

            result += content;
            result += "</size></voffset></align></line-height>";
            return result;
        }
    }
}
