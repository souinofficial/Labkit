using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;

namespace LabKit.RoundStats
{
    public class RoundStatsTracker
    {
        private static RoundStatsTracker? _instance;
        public static RoundStatsTracker Instance => _instance ??= new RoundStatsTracker();

        private readonly ConcurrentDictionary<string, PlayerRoundStats> _stats = new();

        public PlayerRoundStats GetOrCreate(string playerId)
        {
            return _stats.GetOrAdd(playerId, id => new PlayerRoundStats(id));
        }

        public PlayerRoundStats? Get(string playerId)
        {
            _stats.TryGetValue(playerId, out var stats);
            return stats;
        }

        public bool Has(string playerId) => _stats.ContainsKey(playerId);

        public void Remove(string playerId)
        {
            _stats.TryRemove(playerId, out _);
        }

        public void ResetAll()
        {
            _stats.Clear();
        }

        public IReadOnlyList<PlayerRoundStats> GetLeaderboard(Func<PlayerRoundStats, float> sortBy, int topN = 10)
        {
            return _stats.Values
                .OrderByDescending(sortBy)
                .Take(topN)
                .ToList()
                .AsReadOnly();
        }

        public IReadOnlyList<PlayerRoundStats> GetTopKillers(int topN = 5)
        {
            return GetLeaderboard(s => s.Kills, topN);
        }

        public IReadOnlyList<PlayerRoundStats> GetTopDamageDealt(int topN = 5)
        {
            return GetLeaderboard(s => s.DamageDealt, topN);
        }

        public IEnumerable<PlayerRoundStats> GetAll() => _stats.Values;
    }
}
