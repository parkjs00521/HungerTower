using UnityEngine;

public class DroppedItem : MonoBehaviour, IInteraction
{
    [Header("Item Info")]
    public ItemData itemData;
    public int amount = 1;

    public void Interact()
    {
        if (InventoryManager.Instance.AddItem(itemData, amount))
        {
            Debug.Log($"{itemData.itemName}을(를) 획득했습니다.");
            Destroy(gameObject); // 획득 성공 시 월드에서 제거
        }
    }

    public string GetInteractText()
    {
        return $"{itemData.itemName} 획득 (E)";
    }
}