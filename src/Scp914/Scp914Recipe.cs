using System;

namespace LabKit.Scp914
{
    internal static class Rng
    {
        internal static readonly Random Instance = new Random();
    }
    public enum Scp914KnobSetting
    {
        Rough = 0,
        Coarse = 1,
        OneToOne = 2,
        Fine = 3,
        VeryFine = 4
    }

    public class Scp914Recipe<TInput, TOutput>
    {
        public string RecipeId { get; }
        public TInput Input { get; }
        public TOutput Output { get; }
        public Scp914KnobSetting RequiredSetting { get; }
        public float Chance { get; }
        public bool ConsumeInput { get; }

        public Scp914Recipe(
            string recipeId,
            TInput input,
            TOutput output,
            Scp914KnobSetting setting,
            float chance = 1.0f,
            bool consumeInput = true)
        {
            if (chance < 0f || chance > 1f)
                throw new ArgumentOutOfRangeException(nameof(chance), "Chance must be between 0.0 and 1.0.");

            RecipeId = recipeId;
            Input = input;
            Output = output;
            RequiredSetting = setting;
            Chance = chance;
            ConsumeInput = consumeInput;
        }

        public bool TryGetOutput(out TOutput? result)
        {
            if (Rng.Instance.NextDouble() <= Chance)
            {
                result = Output;
                return true;
            }

            result = default;
            return false;
        }
    }
}
