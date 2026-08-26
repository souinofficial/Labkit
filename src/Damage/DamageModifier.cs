using System;

namespace LabKit.Damage
{
    public class DamageContext
    {
        public string AttackerId { get; set; }
        public string VictimId { get; set; }
        public float RawDamage { get; set; }
        public float FinalDamage { get; set; }
        public string DamageType { get; set; }
        public bool IsCancelled { get; set; } = false;

        public DamageContext(string attackerId, string victimId, float rawDamage, string damageType = "Generic")
        {
            AttackerId = attackerId;
            VictimId = victimId;
            RawDamage = rawDamage;
            FinalDamage = rawDamage;
            DamageType = damageType;
        }
    }

    public abstract class DamageModifier
    {
        public abstract string ModifierId { get; }
        public abstract int Priority { get; }
        public abstract void Apply(DamageContext context);
    }
}
