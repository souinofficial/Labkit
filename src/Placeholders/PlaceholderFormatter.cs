using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace LabKit.Placeholders
{
    public static class PlaceholderFormatter
    {
        private static readonly ConcurrentDictionary<string, Func<string>> _globalTags = new();
        private static readonly Regex _placeholderRegex = new(@"\{([a-zA-Z0-9_\-\.]+)\}", RegexOptions.Compiled);
        private static readonly Random _rng = new Random();

        static PlaceholderFormatter()
        {
            _globalTags["time"] = () => DateTime.Now.ToString("HH:mm:ss");
            _globalTags["date"] = () => DateTime.Now.ToString("yyyy-MM-dd");
            _globalTags["utc_time"] = () => DateTime.UtcNow.ToString("HH:mm:ss");
            _globalTags["random_hex"] = () => $"#{_rng.Next(0x1000000):X6}";
        }

        public static void RegisterGlobal(string tag, Func<string> valueSupplier)
        {
            string cleanTag = tag.Trim('{', '}').ToLowerInvariant();
            _globalTags[cleanTag] = valueSupplier;
        }

        public static string Format(string input, IDictionary<string, object?>? context = null)
        {
            if (string.IsNullOrEmpty(input)) return string.Empty;

            return _placeholderRegex.Replace(input, match =>
            {
                string key = match.Groups[1].Value.ToLowerInvariant();

                if (context != null)
                {
                    foreach (var kvp in context)
                    {
                        if (string.Equals(kvp.Key.Trim('{', '}'), key, StringComparison.OrdinalIgnoreCase))
                        {
                            return kvp.Value?.ToString() ?? string.Empty;
                        }
                    }
                }

                if (_globalTags.TryGetValue(key, out var supplier))
                {
                    return supplier();
                }

                return match.Value;
            });
        }
    }
}
