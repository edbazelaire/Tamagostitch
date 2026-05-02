using System;
using System.Collections.Generic;

namespace TamagoStitch
{
    public enum KitchenIngredientCategory
    {
        Sugar,
        Salt,
        Neutral,
        Bad
    }

    public enum KitchenBadFoodReaction
    {
        None,
        SpicySmoke,
        Puke,
        SoapBubbles
    }

    [Serializable]
    public readonly struct KitchenIngredientInfo
    {
        public KitchenIngredientInfo(
            Ingredient id,
            string displayName,
            string spriteName,
            KitchenIngredientCategory category,
            KitchenBadFoodReaction badReaction = KitchenBadFoodReaction.None)
        {
            Id = id;
            DisplayName = displayName;
            SpriteName = spriteName;
            Category = category;
            BadReaction = badReaction;
        }

        public Ingredient Id { get; }
        public string DisplayName { get; }
        public string SpriteName { get; }
        public KitchenIngredientCategory Category { get; }
        public KitchenBadFoodReaction BadReaction { get; }
    }

    [Serializable]
    public readonly struct KitchenRecipeStep
    {
        public KitchenRecipeStep(Ingredient ingredient, int amount)
        {
            Ingredient = ingredient;
            Amount = amount;
        }

        public Ingredient Ingredient { get; }
        public int Amount { get; }
    }

    [Serializable]
    public readonly struct KitchenRecipe
    {
        public KitchenRecipe(RecipeType type, string name, string cakeSpriteName, KitchenRecipeStep[] steps)
        {
            Type = type;
            Name = name;
            CakeSpriteName = cakeSpriteName;
            Steps = steps;
        }

        public RecipeType Type { get; }
        public string Name { get; }
        public string CakeSpriteName { get; }
        public KitchenRecipeStep[] Steps { get; }
    }

    [Serializable]
    public readonly struct KitchenCookResult
    {
        public KitchenCookResult(
            bool isGood,
            float quality01,
            RecipeType matchedRecipe,
            string matchedRecipeName,
            string cakeSpriteName,
            KitchenBadFoodReaction badReaction,
            Dictionary<Ingredient, int> usedIngredients)
        {
            IsGood = isGood;
            Quality01 = quality01;
            MatchedRecipe = matchedRecipe;
            MatchedRecipeName = matchedRecipeName;
            CakeSpriteName = cakeSpriteName;
            BadReaction = badReaction;
            UsedIngredients = usedIngredients;
        }

        public bool IsGood { get; }
        public float Quality01 { get; }
        public RecipeType MatchedRecipe { get; }
        public string MatchedRecipeName { get; }
        public string CakeSpriteName { get; }
        public KitchenBadFoodReaction BadReaction { get; }
        public Dictionary<Ingredient, int> UsedIngredients { get; }
    }
}
