using System;

namespace LabKit.RoundStats
{
    public class PlayerRoundStats
    {
        public string PlayerId { get; }
        public int Kills { get; private set; }
        public int Deaths { get; private set; }
        public float DamageDealt { get; private set; }
        public float DamageReceived { get; private set; }
        public int ItemsUsed { get; private set; }
        public int ItemsPickedUp { get; private set; }
        public float DistanceWalked { get; private set; }
        public int TeamKills { get; private set; }
        public int ScpKills { get; private set; }
        public int AssistsGiven { get; private set; }
        public DateTime RoundStartedAt { get; }

        public TimeSpan TimeInRound => DateTime.UtcNow - RoundStartedAt;

        public PlayerRoundStats(string playerId)
        {
            PlayerId = playerId;
            RoundStartedAt = DateTime.UtcNow;
        }

        public void RecordKill(bool isTeamKill = false, bool isScp = false)
        {
            Kills++;
            if (isTeamKill) TeamKills++;
            if (isScp) ScpKills++;
        }

        public void RecordDeath()
        {
            Deaths++;
        }

        public void RecordDamageDealt(float amount)
        {
            DamageDealt += Math.Max(0f, amount);
        }

        public void RecordDamageReceived(float amount)
        {
            DamageReceived += Math.Max(0f, amount);
        }

        public void RecordItemUsed()
        {
            ItemsUsed++;
        }

        public void RecordItemPickedUp()
        {
            ItemsPickedUp++;
        }

        public void RecordDistanceMoved(float units)
        {
            DistanceWalked += Math.Max(0f, units);
        }

        public void RecordAssist()
        {
            AssistsGiven++;
        }

        public float GetKdRatio()
        {
            return Deaths == 0 ? Kills : (float)Kills / Deaths;
        }
    }
}
