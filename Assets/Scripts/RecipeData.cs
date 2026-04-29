using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "New Recipe", menuName = "Inventory/Recipe")]
public class RecipeData : ScriptableObject
{
    public List<Ingredient> ingredients; // 필요한 재료 리스트
    public ItemData resultItem;          // 결과물
    public int resultAmount = 1;         // 결과물 수량
}

[System.Serializable]
public struct Ingredient
{
    public ItemData item;
    public int amount;
}