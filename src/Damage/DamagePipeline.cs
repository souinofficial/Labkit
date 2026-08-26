using System;
using System.Collections.Generic;
using System.Linq;

namespace LabKit.Damage
{
    public class DamagePipeline
    {
        private readonly List<DamageModifier> _modifiers = new();

        public DamagePipeline Add(DamageModifier modifier)
        {
            _modifiers.Add(modifier);
            return this;
        }

        public DamagePipeline Remove(string modifierId)
        {
            _modifiers.RemoveAll(m => m.ModifierId == modifierId);
            return this;
        }

        public DamageContext Process(DamageContext context)
        {
            var ordered = _modifiers.OrderBy(m => m.Priority).ToList();

            foreach (var modifier in ordered)
            {
                if (context.IsCancelled) break;
                modifier.Apply(context);
                context.FinalDamage = Math.Max(0f, context.FinalDamage);
            }

            return context;
        }

        public float Calculate(string attackerId, string victimId, float rawDamage, string damageType = "Generic")
        {
            var ctx = new DamageContext(attackerId, victimId, rawDamage, damageType);
            Process(ctx);
            return ctx.IsCancelled ? 0f : ctx.FinalDamage;
        }

        public static DamagePipeline Create() => new DamagePipeline();
    }

    public class MultiplierModifier : DamageModifier
    {
        public override string ModifierId { get; }
        public override int Priority { get; }
        private readonly float _multiplier;

        public MultiplierModifier(string id, float multiplier, int priority = 0)
        {
            ModifierId = id;
            _multiplier = multiplier;
            Priority = priority;
        }

        public override void Apply(DamageContext context)
        {
            context.FinalDamage *= _multiplier;
        }
    }

    public class FlatModifier : DamageModifier
    {
        public override string ModifierId { get; }
        public override int Priority { get; }
        private readonly float _flat;

        public FlatModifier(string id, float flat, int priority = 0)
        {
            ModifierId = id;
            _flat = flat;
            Priority = priority;
        }

        public override void Apply(DamageContext context)
        {
            context.FinalDamage += _flat;
        }
    }

    public class TypeFilterModifier : DamageModifier
    {
        public override string ModifierId { get; }
        public override int Priority { get; }
        private readonly string _allowedType;
        private readonly DamageModifier _inner;

        public TypeFilterModifier(string id, string damageType, DamageModifier inner, int priority = 0)
        {
            ModifierId = id;
            _allowedType = damageType;
            _inner = inner;
            Priority = priority;
        }

        public override void Apply(DamageContext context)
        {
            if (string.Equals(context.DamageType, _allowedType, StringComparison.OrdinalIgnoreCase))
            {
                _inner.Apply(context);
            }
        }
    }
}
