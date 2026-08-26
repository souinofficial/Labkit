using System;
using System.Collections.Generic;

namespace LabKit.Spawning
{
    public class SpawnRoleEntry
    {
        public string RoleId { get; }
        public int Count { get; set; }
        public float Weight { get; set; }
        public bool IsGuaranteed { get; set; }

        public SpawnRoleEntry(string roleId, int count = 1, float weight = 1f, bool guaranteed = false)
        {
            RoleId = roleId;
            Count = count;
            Weight = weight;
            IsGuaranteed = guaranteed;
        }
    }

    public class SpawnWave
    {
        public string WaveId { get; }
        private readonly List<SpawnRoleEntry> _roles = new();
        private int _totalPlayerLimit = int.MaxValue;
        private bool _shuffleOrder = true;

        public SpawnWave(string waveId)
        {
            WaveId = waveId;
        }

        public static SpawnWave Create(string waveId) => new SpawnWave(waveId);

        public SpawnWave AddRole(string roleId, int count = 1, float weight = 1f)
        {
            _roles.Add(new SpawnRoleEntry(roleId, count, weight, guaranteed: false));
            return this;
        }

        public SpawnWave AddGuaranteedRole(string roleId, int count = 1)
        {
            _roles.Add(new SpawnRoleEntry(roleId, count, weight: 0f, guaranteed: true));
            return this;
        }

        public SpawnWave WithPlayerLimit(int limit)
        {
            _totalPlayerLimit = limit;
            return this;
        }

        public SpawnWave Shuffle(bool shuffle = true)
        {
            _shuffleOrder = shuffle;
            return this;
        }

        public List<(string PlayerId, string RoleId)> Assign(IList<string> playerIds)
        {
            var assignments = new List<(string, string)>();
            var available = new List<string>(playerIds);
            var rng = new Random();

            if (_shuffleOrder)
            {
                for (int i = available.Count - 1; i > 0; i--)
                {
                    int j = rng.Next(i + 1);
                    (available[i], available[j]) = (available[j], available[i]);
                }
            }

            int playerIndex = 0;

            foreach (var entry in _roles)
            {
                if (!entry.IsGuaranteed) continue;
                for (int i = 0; i < entry.Count && playerIndex < available.Count && assignments.Count < _totalPlayerLimit; i++, playerIndex++)
                {
                    assignments.Add((available[playerIndex], entry.RoleId));
                }
            }

            double totalWeight = 0;
            foreach (var entry in _roles)
            {
                if (!entry.IsGuaranteed) totalWeight += entry.Weight;
            }

            while (playerIndex < available.Count && assignments.Count < _totalPlayerLimit && totalWeight > 0)
            {
                double roll = rng.NextDouble() * totalWeight;
                double cumulative = 0;

                foreach (var entry in _roles)
                {
                    if (entry.IsGuaranteed) continue;
                    cumulative += entry.Weight;
                    if (roll <= cumulative)
                    {
                        assignments.Add((available[playerIndex], entry.RoleId));
                        playerIndex++;
                        break;
                    }
                }
            }

            return assignments;
        }
    }
}
