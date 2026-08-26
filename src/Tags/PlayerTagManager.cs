using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LabKit.Tags
{
    public class PlayerTagManager
    {
        private static PlayerTagManager? _instance;
        public static PlayerTagManager Instance => _instance ??= new PlayerTagManager();

        private readonly ConcurrentDictionary<string, List<PlayerTag>> _playerTags = new();

        public void AddTag(string playerId, PlayerTag tag)
        {
            var list = _playerTags.GetOrAdd(playerId, _ => new List<PlayerTag>());
            lock (list)
            {
                list.RemoveAll(t => t.TagId == tag.TagId);
                list.Add(tag);
            }
        }

        public bool RemoveTag(string playerId, string tagId)
        {
            if (!_playerTags.TryGetValue(playerId, out var list)) return false;
            lock (list) return list.RemoveAll(t => t.TagId == tagId) > 0;
        }

        public string? GetRenderedTags(string playerId, string separator = " ")
        {
            if (!_playerTags.TryGetValue(playerId, out var list)) return null;

            List<PlayerTag> active;
            lock (list)
            {
                list.RemoveAll(t => t.IsExpired);
                active = list.OrderByDescending(t => t.Priority).ToList();
            }

            if (active.Count == 0) return null;

            var sb = new StringBuilder();
            for (int i = 0; i < active.Count; i++)
            {
                sb.Append(active[i].Render());
                if (i < active.Count - 1) sb.Append(separator);
            }

            return sb.ToString();
        }

        public PlayerTag? GetHighestPriorityTag(string playerId)
        {
            if (!_playerTags.TryGetValue(playerId, out var list)) return null;
            lock (list)
            {
                list.RemoveAll(t => t.IsExpired);
                return list.OrderByDescending(t => t.Priority).FirstOrDefault();
            }
        }

        public void AddTagTimed(string playerId, PlayerTag tag, float durationSeconds)
        {
            tag.ExpireAtUtc = DateTime.UtcNow.AddSeconds(durationSeconds);
            AddTag(playerId, tag);
        }

        public void ClearPlayer(string playerId)
        {
            _playerTags.TryRemove(playerId, out _);
        }

        public void ClearAll()
        {
            _playerTags.Clear();
        }
    }
}
