using System;
using System.Text.RegularExpressions;

namespace LabKit.Loot
{
    public static class DiceRoller
    {
        private static readonly Random _rng = new Random();
        private static readonly Regex _diceNotationRegex = new(@"^(\d+)?d(\d+)([+-]\d+)?$", RegexOptions.Compiled | RegexOptions.IgnoreCase);

        public static int Roll(int sides = 6)
        {
            if (sides <= 1) return 1;
            lock (_rng)
            {
                return _rng.Next(1, sides + 1);
            }
        }

        public static int RollDice(int count, int sides, int modifier = 0)
        {
            if (count <= 0 || sides <= 0) return modifier;

            int total = modifier;
            lock (_rng)
            {
                for (int i = 0; i < count; i++)
                {
                    total += _rng.Next(1, sides + 1);
                }
            }
            return total;
        }

        public static bool RollChance(float percentage)
        {
            if (percentage <= 0f) return false;
            if (percentage >= 100f) return true;

            lock (_rng)
            {
                return (_rng.NextDouble() * 100.0) < percentage;
            }
        }

        public static bool TryParseAndRoll(string notation, out int result)
        {
            result = 0;
            if (string.IsNullOrWhiteSpace(notation)) return false;

            var match = _diceNotationRegex.Match(notation.Trim());
            if (!match.Success) return false;

            int count = string.IsNullOrEmpty(match.Groups[1].Value) ? 1 : int.Parse(match.Groups[1].Value);
            int sides = int.Parse(match.Groups[2].Value);
            int modifier = string.IsNullOrEmpty(match.Groups[3].Value) ? 0 : int.Parse(match.Groups[3].Value);

            result = RollDice(count, sides, modifier);
            return true;
        }
    }
}
