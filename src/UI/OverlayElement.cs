using System;

namespace LabKit.UI
{
    public class OverlayElement
    {
        public string Id { get; set; }
        public Func<string, string?> ContentProvider { get; set; }
        public float VerticalOffsetPixels { get; set; }
        public float? HorizontalPosPixels { get; set; }
        public string Alignment { get; set; } = "center";
        public int Priority { get; set; } = 0;
        public DateTime? ExpireAtUtc { get; set; }
        public Func<string, bool>? VisibilityFilter { get; set; }

        public bool IsExpired => ExpireAtUtc.HasValue && DateTime.UtcNow > ExpireAtUtc.Value;

        public OverlayElement(
            string id,
            Func<string, string?> contentProvider,
            float verticalOffsetPixels = 0f,
            string alignment = "center",
            int priority = 0,
            float? durationSeconds = null)
        {
            Id = id ?? throw new ArgumentNullException(nameof(id));
            ContentProvider = contentProvider ?? throw new ArgumentNullException(nameof(contentProvider));
            VerticalOffsetPixels = verticalOffsetPixels;
            Alignment = alignment;
            Priority = priority;

            if (durationSeconds.HasValue && durationSeconds.Value > 0)
            {
                ExpireAtUtc = DateTime.UtcNow.AddSeconds(durationSeconds.Value);
            }
        }
    }
}
