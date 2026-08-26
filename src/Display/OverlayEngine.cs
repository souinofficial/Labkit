using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text;

namespace LabKit.Display
{
    public class OverlayEngine
    {
        private static OverlayEngine? _instance;
        public static OverlayEngine Instance => _instance ??= new OverlayEngine();

        private readonly ConcurrentDictionary<string, DisplayElement> _globals = new();
        private readonly ConcurrentDictionary<string, ConcurrentDictionary<string, DisplayElement>> _playerElements = new();

        public void AddGlobal(DisplayElement element)
        {
            _globals[element.Id] = element;
        }

        public void AddPlayer(string playerId, DisplayElement element)
        {
            var dict = _playerElements.GetOrAdd(playerId, _ => new ConcurrentDictionary<string, DisplayElement>());
            dict[element.Id] = element;
        }

        public bool RemoveGlobal(string elementId)
        {
            return _globals.TryRemove(elementId, out _);
        }

        public bool RemovePlayer(string playerId, string elementId)
        {
            if (_playerElements.TryGetValue(playerId, out var dict))
            {
                return dict.TryRemove(elementId, out _);
            }
            return false;
        }

        public string? Render(string playerId)
        {
            var list = new List<DisplayElement>();

            foreach (var kvp in _globals)
            {
                if (kvp.Value.IsExpired) { _globals.TryRemove(kvp.Key, out _); continue; }
                if (kvp.Value.Filter == null || kvp.Value.Filter(playerId)) list.Add(kvp.Value);
            }

            if (_playerElements.TryGetValue(playerId, out var playerDict))
            {
                foreach (var kvp in playerDict)
                {
                    if (kvp.Value.IsExpired) { playerDict.TryRemove(kvp.Key, out _); continue; }
                    if (kvp.Value.Filter == null || kvp.Value.Filter(playerId)) list.Add(kvp.Value);
                }
            }

            if (list.Count == 0) return null;

            list.Sort((a, b) => b.Priority.CompareTo(a.Priority));

            var sb = new StringBuilder(512);
            foreach (var el in list)
            {
                string rendered = el.Render(playerId);
                if (!string.IsNullOrEmpty(rendered))
                {
                    sb.AppendLine(rendered);
                }
            }

            return sb.ToString().TrimEnd();
        }

        public void CleanupPlayer(string playerId)
        {
            _playerElements.TryRemove(playerId, out _);
        }
    }
}
