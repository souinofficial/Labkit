using System;
using System.Text;
using System.Text.RegularExpressions;

namespace LabKit.UI
{
    public static class TextSanitizer
    {
        private static readonly Regex _richTextTagRegex = new(@"<[^>]*>", RegexOptions.Compiled);
        private static readonly Regex _whitespaceRegex = new(@"\s+", RegexOptions.Compiled);

        public static string StripTags(string input)
        {
            if (string.IsNullOrEmpty(input)) return string.Empty;
            return _richTextTagRegex.Replace(input, string.Empty);
        }

        public static string EscapeTags(string input)
        {
            if (string.IsNullOrEmpty(input)) return string.Empty;
            return input.Replace("<", "\uFF1C").Replace(">", "\uFF1E");
        }

        public static string NormalizeWhitespace(string input)
        {
            if (string.IsNullOrEmpty(input)) return string.Empty;
            return _whitespaceRegex.Replace(input, " ").Trim();
        }

        public static string Truncate(string input, int maxLength, string suffix = "...")
        {
            if (string.IsNullOrEmpty(input) || maxLength <= 0) return string.Empty;
            if (input.Length <= maxLength) return input;

            int cutLen = Math.Max(0, maxLength - (suffix?.Length ?? 0));
            return input.Substring(0, cutLen) + (suffix ?? string.Empty);
        }

        public static string FilterAllowed(string input, Func<char, bool> predicate)
        {
            if (string.IsNullOrEmpty(input)) return string.Empty;

            var sb = new StringBuilder(input.Length);
            foreach (char c in input)
            {
                if (predicate(c))
                {
                    sb.Append(c);
                }
            }
            return sb.ToString();
        }
    }
}
