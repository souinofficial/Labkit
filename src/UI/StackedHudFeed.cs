using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;

namespace LabKit.UI
{
    public class HudFeedItem
    {
        public string Id { get; }
        public string SenderId { get; }
        public string SenderName { get; }
        public string Content { get; }
        public string Category { get; }
        public string ColorHex { get; }
        public Vector3? WorldPosition { get; }
        public DateTime ExpireAtUtc { get; }

        public bool IsExpired => DateTime.UtcNow >= ExpireAtUtc;

        public HudFeedItem(
            string id,
            string senderId,
            string senderName,
            string content,
            string category = "DEFAULT",
            string colorHex = "#FFFFFF",
            float durationSeconds = 5f,
            Vector3? worldPosition = null)
        {
            Id = id;
            SenderId = senderId;
            SenderName = senderName;
            Content = content;
            Category = category;
            ColorHex = colorHex;
            WorldPosition = worldPosition;
            ExpireAtUtc = DateTime.UtcNow.AddSeconds(Math.Max(0.5f, durationSeconds));
        }
    }

    public class StackedHudFeed
    {
        private static StackedHudFeed? _instance;
        public static StackedHudFeed Instance => _instance ??= new StackedHudFeed();

        private readonly ConcurrentDictionary<string, HudFeedItem> _items = new();

        public void Push(HudFeedItem item)
        {
            _items[item.Id] = item;
        }

        public void Push(
            string senderId,
            string senderName,
            string content,
            string category = "DEFAULT",
            string colorHex = "#FFFFFF",
            float durationSeconds = 5f,
            Vector3? worldPosition = null)
        {
            var item = new HudFeedItem(
                Guid.NewGuid().ToString("N"),
                senderId,
                senderName,
                content,
                category,
                colorHex,
                durationSeconds,
                worldPosition);

            Push(item);
        }

        public string RenderForPlayer(
            Vector3 playerPosition,
            float maxRange = 15f,
            int maxVisible = 6,
            int fontSizePercent = 60,
            string format = "<b><color={nameColor}>{playerName}</color> | <color={msgColor}>{category}: {text}</color></b>",
            string nameColor = "#CCCCCC")
        {
            CleanupExpired();

            var visible = _items.Values
                .Where(item => !item.IsExpired)
                .Where(item => !item.WorldPosition.HasValue || Vector3.Distance(playerPosition, item.WorldPosition.Value) <= maxRange)
                .OrderBy(item => item.ExpireAtUtc)
                .Take(maxVisible)
                .ToList();

            if (visible.Count == 0) return string.Empty;

            var sb = new StringBuilder(512);
            foreach (var item in visible)
            {
                string line = format
                    .Replace("{nameColor}", nameColor)
                    .Replace("{playerName}", item.SenderName)
                    .Replace("{msgColor}", item.ColorHex)
                    .Replace("{category}", item.Category)
                    .Replace("{text}", item.Content);

                sb.AppendLine($"<size={fontSizePercent}%>{line}</size>");
            }

            return sb.ToString().TrimEnd();
        }

        public void CleanupExpired()
        {
            var now = DateTime.UtcNow;
            foreach (var kvp in _items)
            {
                if (kvp.Value.ExpireAtUtc <= now)
                {
                    _items.TryRemove(kvp.Key, out _);
                }
            }
        }

        public void Clear()
        {
            _items.Clear();
        }
    }
}
