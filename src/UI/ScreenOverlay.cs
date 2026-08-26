using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LabKit.UI
{
    public class ScreenOverlay
    {
        private static ScreenOverlay? _instance;
        public static ScreenOverlay Instance => _instance ??= new ScreenOverlay();

        private readonly ConcurrentDictionary<string, OverlayElement> _globalElements = new();
        private readonly ConcurrentDictionary<string, ConcurrentDictionary<string, OverlayElement>> _playerElements = new();

        public void AddGlobal(OverlayElement element)
        {
            _globalElements[element.Id] = element;
        }

        public void AddPlayer(string playerId, OverlayElement element)
        {
            var dict = _playerElements.GetOrAdd(playerId, _ => new ConcurrentDictionary<string, OverlayElement>());
            dict[element.Id] = element;
        }

        public bool RemoveGlobal(string elementId)
        {
            return _globalElements.TryRemove(elementId, out _);
        }

        public bool RemovePlayer(string playerId, string elementId)
        {
            if (_playerElements.TryGetValue(playerId, out var dict))
            {
                return dict.TryRemove(elementId, out _);
            }
            return false;
        }

        public string? RenderForPlayer(string playerId)
        {
            var list = new List<OverlayElement>();

            foreach (var kvp in _globalElements)
            {
                if (kvp.Value.IsExpired)
                {
                    _globalElements.TryRemove(kvp.Key, out _);
                    continue;
                }

                if (kvp.Value.VisibilityFilter == null || kvp.Value.VisibilityFilter(playerId))
                {
                    list.Add(kvp.Value);
                }
            }

            if (_playerElements.TryGetValue(playerId, out var playerDict))
            {
                foreach (var kvp in playerDict)
                {
                    if (kvp.Value.IsExpired)
                    {
                        playerDict.TryRemove(kvp.Key, out _);
                        continue;
                    }

                    if (kvp.Value.VisibilityFilter == null || kvp.Value.VisibilityFilter(playerId))
                    {
                        list.Add(kvp.Value);
                    }
                }
            }

            if (list.Count == 0) return null;

            list.Sort((a, b) => b.Priority.CompareTo(a.Priority));

            var sb = new StringBuilder(512);

            foreach (var el in list)
            {
                string? content = el.ContentProvider(playerId);
                if (string.IsNullOrEmpty(content)) continue;

                sb.Append($"<align={el.Alignment}><voffset={el.VerticalOffsetPixels:F0}px>");
                if (el.HorizontalPosPixels.HasValue)
                {
                    sb.Append($"<pos={el.HorizontalPosPixels.Value:F0}px>");
                }
                sb.Append(content);
                sb.Append("</voffset></align>");
            }

            return sb.ToString();
        }

        public void CleanupPlayer(string playerId)
        {
            _playerElements.TryRemove(playerId, out _);
        }
    }
}
