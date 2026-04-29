using UnityEngine;

public class CraftingTable : MonoBehaviour, IInteraction
{
    [SerializeField] private RecipeData recipe;

    public void Interact()
    {
        if (recipe != null)
        {
            CraftingUI.Instance.ToggleCraftingWindow(recipe);
        }
    }

    // UI에서 버튼을 눌렀을 때 실제로 실행될 로직
    public static void PerformCraft(RecipeData recipe)
    {
        // 1. 재료 소모
        foreach (var ing in recipe.ingredients)
        {
            RemoveItem(ing.item, ing.amount);
        }

        // 2. 결과물 증정
        InventoryManager.Instance.AddItem(recipe.resultItem, recipe.resultAmount);
        InventoryUI.Instance.Refresh();
    }

    private static void RemoveItem(ItemData item, int amount)
    {
        int remain = amount;
        for (int i = 0; i < InventoryManager.Instance.slotCount; i++)
        {
            var slot = InventoryManager.Instance.slotDict[i];
            if (slot.item == item)
            {
                if (slot.count > remain) { slot.count -= remain; remain = 0; }
                else { remain -= slot.count; slot.Clear(); }
            }
            if (remain <= 0) break;
        }
    }

    public string GetInteractText() => "제작대 사용 (E)";
}