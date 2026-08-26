using System;
using System.Text;

namespace LabKit.UI
{
    public static class StatusHud
    {
        public static string FormatTps(float tps, float goodThreshold = 18f, float warningThreshold = 12f)
        {
            string color = tps >= goodThreshold ? "#00FF00" : (tps >= warningThreshold ? "#FFFF00" : "#FF0000");
            return $"<color={color}>{tps:0.0}</color>";
        }

        public static string BuildProgressBar(
            float current,
            float max,
            int barLength = 10,
            char filledChar = '█',
            char emptyChar = '░',
            string filledColor = "#00FF00",
            string emptyColor = "#555555")
        {
            if (max <= 0f) max = 1f;
            float ratio = Math.Max(0f, Math.Min(1f, current / max));
            int filledCount = (int)Math.Round(ratio * barLength);
            int emptyCount = Math.Max(0, barLength - filledCount);

            var sb = new StringBuilder(64);
            if (filledCount > 0)
            {
                sb.Append($"<color={filledColor}>");
                sb.Append(new string(filledChar, filledCount));
                sb.Append("</color>");
            }
            if (emptyCount > 0)
            {
                sb.Append($"<color={emptyColor}>");
                sb.Append(new string(emptyChar, emptyCount));
                sb.Append("</color>");
            }

            return sb.ToString();
        }

        public static string FormatStatusBar(
            string title,
            string titleColor,
            float tps,
            int onlinePlayers,
            int maxPlayers,
            string playerName,
            string playerId,
            int fontSizePercent = 70)
        {
            string tpsFormatted = FormatTps(tps);
            string content = $"<b><color={titleColor}>{title}</color></b> | <color=#CCCCCC>TPS:</color> {tpsFormatted} | <color=#CCCCCC>Players:</color> {onlinePlayers}/{maxPlayers} | <color=#00FFFF>{playerName} ({playerId})</color>";
            return $"<size={fontSizePercent}%>{content}</size>";
        }

        public static string FormatCustomInfo(string customInfo, string roleColorHex = "#FFFFFF", int fontSizePercent = 60)
        {
            if (string.IsNullOrEmpty(customInfo)) return string.Empty;
            string clean = customInfo.Replace("\n", " ").Replace("\r", " ");
            return $"<align=center><size={fontSizePercent}%><color={roleColorHex}>{clean}</color></size></align>";
        }
    }
}
