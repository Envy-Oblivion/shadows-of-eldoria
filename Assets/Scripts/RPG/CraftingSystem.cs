using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class RecipeIngredient
{
    public string itemId;
    public int amount = 1;
}

[Serializable]
public class CraftingRecipe
{
    public string recipeId;
    public List<RecipeIngredient> ingredients = new List<RecipeIngredient>();
    public string resultItemId;
    public int resultAmount = 1;
}

public class CraftingSystem : MonoBehaviour
{
    [SerializeField] private InventorySystem inventory;
    [SerializeField] private List<CraftingRecipe> recipes = new List<CraftingRecipe>();

    private void Awake()
    {
        if (inventory == null) inventory = GetComponent<InventorySystem>();
    }

    public bool CanCraft(string recipeId)
    {
        CraftingRecipe recipe = recipes.Find(r => r.recipeId == recipeId);
        if (recipe == null || inventory == null || string.IsNullOrWhiteSpace(recipe.resultItemId)) return false;

        foreach (RecipeIngredient ingredient in recipe.ingredients)
            if (ingredient == null || inventory.CountItem(ingredient.itemId) < ingredient.amount) return false;

        return inventory.CanAddItem(recipe.resultItemId);
    }

    public bool Craft(string recipeId)
    {
        if (!CanCraft(recipeId)) return false;
        CraftingRecipe recipe = recipes.Find(r => r.recipeId == recipeId);

        foreach (RecipeIngredient ingredient in recipe.ingredients)
            if (!inventory.RemoveItem(ingredient.itemId, ingredient.amount)) return false;

        return inventory.AddItem(recipe.resultItemId, recipe.resultAmount);
    }

    public void RegisterRecipe(CraftingRecipe recipe)
    {
        if (recipe == null || string.IsNullOrWhiteSpace(recipe.recipeId)) return;
        recipes.RemoveAll(r => r.recipeId == recipe.recipeId);
        recipes.Add(recipe);
    }
}