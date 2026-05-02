using System.Collections.Generic;

namespace TamagoStitch
{
    public static class KitchenCatalog
    {
        public static readonly KitchenIngredientInfo[] Ingredients =
        {
            new(Ingredient.Oeuf, "Oeuf", "oeuf", KitchenIngredientCategory.Neutral),
            new(Ingredient.Farine, "Farine", "farine", KitchenIngredientCategory.Neutral),
            new(Ingredient.Beurre, "Beurre", "beurre", KitchenIngredientCategory.Neutral),
            new(Ingredient.Sucre, "Sucre", "sucre", KitchenIngredientCategory.Sugar),
            new(Ingredient.Lait, "Lait", "lait", KitchenIngredientCategory.Neutral),
            new(Ingredient.Chocolat, "Chocolat", "chocolat", KitchenIngredientCategory.Sugar),
            new(Ingredient.Fraise, "Fraise", "fraise", KitchenIngredientCategory.Sugar),
            new(Ingredient.Miel, "Miel", "miel", KitchenIngredientCategory.Sugar),
            new(Ingredient.Vanille, "Vanille", "vanille", KitchenIngredientCategory.Sugar),
            new(Ingredient.Creme, "Creme", "Creme", KitchenIngredientCategory.Sugar),
            new(Ingredient.Oignon, "Oignon", "oignon", KitchenIngredientCategory.Salt),
            new(Ingredient.Carotte, "Carotte", "carotte", KitchenIngredientCategory.Salt),
            new(Ingredient.Tomate, "Tomate", "Tomate", KitchenIngredientCategory.Salt),
            new(Ingredient.Ail, "Ail", "ail", KitchenIngredientCategory.Salt),
            new(Ingredient.Champignon, "Champignon", "champignon", KitchenIngredientCategory.Salt),
            new(Ingredient.Citron, "Citron", "citron", KitchenIngredientCategory.Sugar),
            new(Ingredient.Fromage, "Fromage", "fromage", KitchenIngredientCategory.Salt),
            new(Ingredient.Piment, "Piment", "Piment", KitchenIngredientCategory.Bad, KitchenBadFoodReaction.SpicySmoke),
            new(Ingredient.Savon, "Savon", "savon", KitchenIngredientCategory.Bad, KitchenBadFoodReaction.SoapBubbles),
            new(Ingredient.Caca, "Caca", "caca", KitchenIngredientCategory.Bad, KitchenBadFoodReaction.Puke),
            new(Ingredient.PoissonPourri, "Poisson pourri", "poisson_pourri", KitchenIngredientCategory.Bad, KitchenBadFoodReaction.Puke),
        };

        public static readonly KitchenRecipe[] Recipes =
        {
            new(RecipeType.Cookies, "Cookies", "Cookie", new[]
            {
                Step(Ingredient.Beurre, 2),
                Step(Ingredient.Sucre, 1),
                Step(Ingredient.Oeuf, 1),
                Step(Ingredient.Farine, 2),
                Step(Ingredient.Chocolat, 1),
            }),
            new(RecipeType.Brownie, "Brownie", "Brownie", new[]
            {
                Step(Ingredient.Beurre, 2),
                Step(Ingredient.Chocolat, 3),
                Step(Ingredient.Oeuf, 2),
                Step(Ingredient.Sucre, 1),
                Step(Ingredient.Farine, 1),
            }),
            new(RecipeType.GateauFraises, "Gateau aux fraises", "GâteauxFraises", new[]
            {
                Step(Ingredient.Oeuf, 2),
                Step(Ingredient.Farine, 1),
                Step(Ingredient.Creme, 2),
                Step(Ingredient.Fraise, 3),
                Step(Ingredient.Sucre, 1),
            }),
            new(RecipeType.Macarons, "Macarons trois couleurs", "3Couleurs", new[]
            {
                Step(Ingredient.Oeuf, 2),
                Step(Ingredient.Sucre, 2),
                Step(Ingredient.Farine, 1),
                Step(Ingredient.Creme, 1),
                Step(Ingredient.Vanille, 1),
            }),
            new(RecipeType.TarteFruitsRouges, "Tarte aux fruits rouges", "TarteFruitsRouges", new[]
            {
                Step(Ingredient.Farine, 1),
                Step(Ingredient.Beurre, 1),
                Step(Ingredient.Sucre, 1),
                Step(Ingredient.Fraise, 2),
                Step(Ingredient.Creme, 2),
            }),
            new(RecipeType.DonutMiel, "Donut au miel", "Donut", new[]
            {
                Step(Ingredient.Oeuf, 1),
                Step(Ingredient.Farine, 2),
                Step(Ingredient.Lait, 1),
                Step(Ingredient.Sucre, 1),
                Step(Ingredient.Miel, 2),
            }),
            new(RecipeType.EclairChocolat, "Eclair au chocolat", "EclaireChocolat", new[]
            {
                Step(Ingredient.Oeuf, 2),
                Step(Ingredient.Farine, 1),
                Step(Ingredient.Beurre, 1),
                Step(Ingredient.Lait, 1),
                Step(Ingredient.Chocolat, 2),
                Step(Ingredient.Creme, 1),
            }),
            new(RecipeType.GateauChocolat, "Gateau au chocolat", "GateauxChocolat", new[]
            {
                Step(Ingredient.Oeuf, 2),
                Step(Ingredient.Farine, 1),
                Step(Ingredient.Beurre, 1),
                Step(Ingredient.Sucre, 1),
                Step(Ingredient.Chocolat, 2),
            }),
            new(RecipeType.TarteCitron, "Tarte au citron", "TarteCitron", new[]
            {
                Step(Ingredient.Farine, 1),
                Step(Ingredient.Beurre, 1),
                Step(Ingredient.Sucre, 2),
                Step(Ingredient.Oeuf, 2),
                Step(Ingredient.Citron, 2),
            }),
            new(RecipeType.QuicheFromage, "Quiche au fromage", "QuicheFromage", new[]
            {
                Step(Ingredient.Oeuf, 2),
                Step(Ingredient.Farine, 1),
                Step(Ingredient.Lait, 1),
                Step(Ingredient.Fromage, 2),
                Step(Ingredient.Champignon, 1),
            }),
            new(RecipeType.TarteTomate, "Tarte tomate fromage", "TarteTomate", new[]
            {
                Step(Ingredient.Farine, 1),
                Step(Ingredient.Beurre, 1),
                Step(Ingredient.Tomate, 2),
                Step(Ingredient.Fromage, 2),
                Step(Ingredient.Ail, 1),
            }),
            new(RecipeType.SoupeLegumes, "Soupe de legumes", "SoupeLegumes", new[]
            {
                Step(Ingredient.Carotte, 2),
                Step(Ingredient.Oignon, 1),
                Step(Ingredient.Tomate, 1),
                Step(Ingredient.Champignon, 1),
                Step(Ingredient.Ail, 1),
            }),
        };

        public static readonly KitchenDecorationInfo[] Decorations =
        {
            Deco("Bougie", "Bougies_0"),
            Deco("Bougie", "Bougies_1"),
            Deco("Bougie", "Bougies_2"),
            Deco("Bougie", "Bougies_3"),
            Deco("Bougie", "Bougies_4"),
            Deco("Bougie", "Bougies_5"),
            Deco("Bougie", "Bougies_6"),
            Deco("Bougie", "Bougies_7"),
            Deco("Bougie", "Bougies_8"),
            Deco("Bougie", "Bougies_9"),
            Deco("Bougie", "Bougies_10"),
            Deco("Bougie", "Bougies_11"),
            Deco("Bougie", "Bougies_12"),
            Deco("Bougie", "Bougies_13"),
            Deco("Bougie", "Bougies_14"),
            Deco("Deco", "Decorations_02_0"),
            Deco("Deco", "Decorations_02_1"),
            Deco("Deco", "Decorations_02_2"),
            Deco("Deco", "Decorations_02_3"),
            Deco("Deco", "Decorations_02_4"),
            Deco("Deco", "Decorations_02_5"),
            Deco("Deco", "Decorations_02_6"),
            Deco("Deco", "Decorations_02_7"),
            Deco("Deco", "Decorations_02_8"),
            Deco("Deco", "Decorations_02_9"),
            Deco("Deco", "Decorations_02_10"),
            Deco("Deco", "Decorations_02_11"),
            Deco("Deco", "Decorations_02_12"),
            Deco("Parasol", "Parasol_01"),
            Deco("Parasol", "Parasol_02"),
            Deco("Parasol", "Parasol_03"),
        };

        private static readonly Dictionary<Ingredient, int> IngredientIndexes = BuildIngredientIndexes();

        public static int GetIngredientIndex(Ingredient ingredient)
        {
            return IngredientIndexes.TryGetValue(ingredient, out int index) ? index : -1;
        }

        public static KitchenIngredientInfo GetIngredient(Ingredient ingredient)
        {
            int index = GetIngredientIndex(ingredient);
            return index >= 0 ? Ingredients[index] : default;
        }

        public static Dictionary<Ingredient, int> RecipeToCounts(KitchenRecipe recipe)
        {
            var counts = new Dictionary<Ingredient, int>();
            foreach (var step in recipe.Steps)
                counts[step.Ingredient] = step.Amount;
            return counts;
        }

        private static Dictionary<Ingredient, int> BuildIngredientIndexes()
        {
            var indexes = new Dictionary<Ingredient, int>();
            for (int i = 0; i < Ingredients.Length; i++)
                indexes[Ingredients[i].Id] = i;
            return indexes;
        }

        private static KitchenRecipeStep Step(Ingredient ingredient, int amount)
        {
            return new KitchenRecipeStep(ingredient, amount);
        }

        private static KitchenDecorationInfo Deco(string displayName, string spriteName)
        {
            return new KitchenDecorationInfo(displayName, spriteName);
        }
    }

    public readonly struct KitchenDecorationInfo
    {
        public KitchenDecorationInfo(string displayName, string spriteName)
        {
            DisplayName = displayName;
            SpriteName = spriteName;
        }

        public string DisplayName { get; }
        public string SpriteName { get; }
    }
}
