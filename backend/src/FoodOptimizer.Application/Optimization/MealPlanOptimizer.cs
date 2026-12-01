namespace FoodOptimizer.Application.Optimization;

public interface IMealPlanOptimizer
{
    /// <summary>
    /// Finds every combination of recipes that feeds the maximum number of people
    /// without using more of any ingredient than is in stock.
    /// </summary>
    OptimizationResult Optimize(
        IReadOnlyList<RecipeDefinition> recipes,
        IReadOnlyDictionary<string, int> stock,
        int maxPlans = MealPlanOptimizer.DefaultMaxPlans);
}

/// <summary>
/// Exact solver for the "feed the most people" problem (a small bounded integer knapsack
/// with several resource limits).
/// </summary>
/// <remarks>
/// Uses depth-first branch and bound:
/// <list type="number">
///   <item>Recipes are explored highest-feeding first so a strong answer is found early.</item>
///   <item>For each recipe we try every batch count from the most the stock allows down to zero.</item>
///   <item>A branch is cut when even an optimistic estimate of what is left cannot reach the best total.
///   Branches that could only <em>tie</em> the best are kept, so all tied plans are returned.</item>
/// </list>
/// The class is pure (no I/O) so it is easy to unit test and reuse.
/// </remarks>
public sealed class MealPlanOptimizer : IMealPlanOptimizer
{
    public const int DefaultMaxPlans = 100;

    public OptimizationResult Optimize(
        IReadOnlyList<RecipeDefinition> recipes,
        IReadOnlyDictionary<string, int> stock,
        int maxPlans = DefaultMaxPlans)
    {
        ArgumentNullException.ThrowIfNull(recipes);
        ArgumentNullException.ThrowIfNull(stock);
        ArgumentOutOfRangeException.ThrowIfLessThan(maxPlans, 1);
        Validate(recipes, stock);

        // Every ingredient mentioned anywhere gets an index; ingredients missing from stock count as zero.
        var ingredientNames = stock.Keys
            .Concat(recipes.SelectMany(r => r.Ingredients.Keys))
            .Distinct(StringComparer.Ordinal)
            .ToArray();
        var indexOf = ingredientNames
            .Select((name, i) => (name, i))
            .ToDictionary(x => x.name, x => x.i, StringComparer.Ordinal);

        var available = new int[ingredientNames.Length];
        foreach (var (name, quantity) in stock)
        {
            available[indexOf[name]] = quantity;
        }

        var requirements = new int[recipes.Count][];
        for (var r = 0; r < recipes.Count; r++)
        {
            requirements[r] = new int[ingredientNames.Length];
            foreach (var (name, quantity) in recipes[r].Ingredients)
            {
                requirements[r][indexOf[name]] += quantity;
            }
        }

        return new Search(recipes, requirements, available, ingredientNames, maxPlans).Run();
    }

    private static void Validate(IReadOnlyList<RecipeDefinition> recipes, IReadOnlyDictionary<string, int> stock)
    {
        foreach (var (name, quantity) in stock)
        {
            if (quantity < 0)
            {
                throw new ArgumentException($"Stock for '{name}' cannot be negative.", nameof(stock));
            }
        }

        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (var recipe in recipes)
        {
            if (!seen.Add(recipe.Name))
            {
                throw new ArgumentException($"Recipe '{recipe.Name}' appears more than once.", nameof(recipes));
            }

            if (recipe.Feeds <= 0)
            {
                throw new ArgumentException($"Recipe '{recipe.Name}' must feed at least one person.", nameof(recipes));
            }

            // A recipe with no ingredients could be made infinitely, so it is rejected.
            if (recipe.Ingredients.Count == 0 || recipe.Ingredients.Values.Any(q => q <= 0))
            {
                throw new ArgumentException(
                    $"Recipe '{recipe.Name}' must list at least one ingredient, each with a positive quantity.",
                    nameof(recipes));
            }
        }
    }

    /// <summary>Holds the mutable state of one search so the optimizer itself stays stateless and thread-safe.</summary>
    private sealed class Search
    {
        private readonly IReadOnlyList<RecipeDefinition> _recipes;
        private readonly int[][] _requirements;
        private readonly int[] _remaining;
        private readonly string[] _ingredientNames;
        private readonly int[] _order;
        private readonly int[] _counts;
        private readonly int _maxPlans;
        private readonly List<MealPlan> _plans = [];
        private int _best;
        private bool _truncated;

        public Search(
            IReadOnlyList<RecipeDefinition> recipes,
            int[][] requirements,
            int[] available,
            string[] ingredientNames,
            int maxPlans)
        {
            _recipes = recipes;
            _requirements = requirements;
            _remaining = (int[])available.Clone();
            _ingredientNames = ingredientNames;
            _maxPlans = maxPlans;
            _counts = new int[recipes.Count];
            _order = Enumerable.Range(0, recipes.Count)
                .OrderByDescending(i => recipes[i].Feeds)
                .ThenBy(i => recipes[i].Name, StringComparer.Ordinal)
                .ToArray();
        }

        public OptimizationResult Run()
        {
            Explore(depth: 0, fed: 0);

            if (_best == 0)
            {
                return new OptimizationResult(0, [], false);
            }

            var ordered = _plans
                .OrderBy(p => p.TotalLeftover)          // least waste first
                .ThenByDescending(p => p.Variety)       // then the most varied menu
                .ThenBy(p => p.Signature, StringComparer.Ordinal) // deterministic
                .ToList();

            return new OptimizationResult(_best, ordered, _truncated);
        }

        private void Explore(int depth, int fed)
        {
            if (depth == _order.Length)
            {
                Record(fed);
                return;
            }

            // Prune: even the optimistic estimate cannot reach the best total. Ties are kept.
            if (fed + UpperBound(depth) < _best)
            {
                return;
            }

            var recipe = _order[depth];
            var feeds = _recipes[recipe].Feeds;

            for (var count = MaxBatches(recipe); count >= 0; count--)
            {
                Consume(recipe, count);
                _counts[recipe] = count;
                Explore(depth + 1, fed + (count * feeds));
                Consume(recipe, -count);
            }

            _counts[recipe] = 0;
        }

        private void Record(int fed)
        {
            if (fed > _best)
            {
                _best = fed;
                _plans.Clear();
                _truncated = false;
            }
            else if (fed < _best)
            {
                return;
            }

            if (_plans.Count >= _maxPlans)
            {
                _truncated = true;
                return;
            }

            _plans.Add(Snapshot(fed));
        }

        /// <summary>Most batches of a recipe the remaining stock allows.</summary>
        private int MaxBatches(int recipe)
        {
            var max = int.MaxValue;
            var needs = _requirements[recipe];
            for (var i = 0; i < needs.Length; i++)
            {
                if (needs[i] > 0)
                {
                    max = Math.Min(max, _remaining[i] / needs[i]);
                }
            }

            return max;
        }

        /// <summary>
        /// Optimistic bound: pretends each remaining recipe could use the whole remaining stock on its own.
        /// It never underestimates, so pruning with it never loses an optimal plan.
        /// </summary>
        private long UpperBound(int depth)
        {
            long bound = 0;
            for (var d = depth; d < _order.Length; d++)
            {
                var recipe = _order[d];
                bound += (long)MaxBatches(recipe) * _recipes[recipe].Feeds;
            }

            return bound;
        }

        private void Consume(int recipe, int count)
        {
            if (count == 0)
            {
                return;
            }

            var needs = _requirements[recipe];
            for (var i = 0; i < needs.Length; i++)
            {
                _remaining[i] -= needs[i] * count;
            }
        }

        private MealPlan Snapshot(int fed)
        {
            var dishes = new Dictionary<string, int>(StringComparer.Ordinal);
            for (var r = 0; r < _recipes.Count; r++)
            {
                if (_counts[r] > 0)
                {
                    dishes[_recipes[r].Name] = _counts[r];
                }
            }

            var leftovers = new Dictionary<string, int>(StringComparer.Ordinal);
            for (var i = 0; i < _ingredientNames.Length; i++)
            {
                leftovers[_ingredientNames[i]] = _remaining[i];
            }

            return new MealPlan(dishes, fed, leftovers);
        }
    }
}
