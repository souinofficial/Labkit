using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;

namespace LabKit.Scp914
{
    public class Scp914RecipeManager<TInput, TOutput>
        where TInput : notnull
    {
        private readonly ConcurrentDictionary<string, Scp914Recipe<TInput, TOutput>> _recipes = new();

        public void Register(Scp914Recipe<TInput, TOutput> recipe)
        {
            _recipes[recipe.RecipeId] = recipe;
        }

        public bool Unregister(string recipeId)
        {
            return _recipes.TryRemove(recipeId, out _);
        }

        public bool TryProcess(TInput input, Scp914KnobSetting setting, out TOutput? output)
        {
            var matching = _recipes.Values
                .Where(r => r.Input!.Equals(input) && r.RequiredSetting == setting)
                .ToList();

            foreach (var recipe in matching)
            {
                if (recipe.TryGetOutput(out output))
                {
                    return true;
                }
            }

            output = default;
            return false;
        }

        public IEnumerable<Scp914Recipe<TInput, TOutput>> GetRecipesFor(TInput input, Scp914KnobSetting setting)
        {
            return _recipes.Values.Where(r => r.Input!.Equals(input) && r.RequiredSetting == setting);
        }

        public void Clear()
        {
            _recipes.Clear();
        }
    }
}
