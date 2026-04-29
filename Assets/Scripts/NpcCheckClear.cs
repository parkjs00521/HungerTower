using UnityEngine;
using UnityEngine.SceneManagement;

public class NpcCheckClear : MonoBehaviour, IInteraction
{
    [Header("Requirement")]
    [SerializeField] private ItemData requiredFood; // 요구하는 음식 데이터
    [SerializeField] private int requiredAmount = 1; // 요구 수량

    [Header("Scene Settings")]
    [SerializeField] private string targetSceneName;

    private bool hasFood = false;

    private bool CheckInventoryForFood()
    {
        int count = 0;
        foreach (var slot in InventoryManager.Instance.slotDict.Values)
        {
            if (slot.item == requiredFood)
            {
                count += slot.count;
            }
        }
        return count >= requiredAmount;
    }

    public void Interact()
    {
        if (CheckInventoryForFood())
        {
            Debug.Log($"{requiredFood.itemName}을 대접했습니다. 스테이지 이동!");

            ConsumeFood();

            if (!string.IsNullOrEmpty(targetSceneName))
            {
                SceneManager.LoadScene(targetSceneName);
            }
        }
        else
        {
            Debug.Log("음식이 부족합니다.");
        }
    }

    private void ConsumeFood()
    {
        int amountToRemove = requiredAmount;

        for (int i = 0; i < InventoryManager.Instance.slotCount; i++)
        {
            var slot = InventoryManager.Instance.slotDict[i];
            if (slot.item == requiredFood)
            {
                if (slot.count > amountToRemove)
                {
                    slot.count -= amountToRemove;
                    amountToRemove = 0;
                }
                else
                {
                    amountToRemove -= slot.count;
                    slot.Clear();
                }
            }
            if (amountToRemove <= 0) break;
        }

        // UI 갱신
        InventoryUI.Instance.Refresh();
    }

    public string GetInteractText()
    {
        if (CheckInventoryForFood())
        {
            return $"음식을 대접하고 다음으로 넘어가기 (E)";
        }
        else
        {
            return $"배고파.... 음식을 대접해야 할 것 같다.";
        }
    }
}