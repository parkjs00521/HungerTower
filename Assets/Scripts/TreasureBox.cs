using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public struct RewardData
{
    public ItemData item;
    public int amount;
}

public class TreasureBox : MonoBehaviour, IInteraction
{
    [Header("Reward Settings")]
    [SerializeField] private List<RewardData> rewards = new List<RewardData>(); // 여러 보상 리스트

    [Header("State")]
    private bool isOpened = false;
    private Animator animator;

    void Awake()
    {
        animator = GetComponent<Animator>();
    }

    public void Interact()
    {
        if (isOpened) return;
        OpenBox();
    }

    private void OpenBox()
    {
        
        bool atLeastOneReceived = false;

        foreach (var reward in rewards)
        {
            if (reward.item != null)
            {
                bool success = InventoryManager.Instance.AddItem(reward.item, reward.amount);
                if (success)
                {
                    atLeastOneReceived = true;
                    Debug.Log($"{reward.item.itemName} x{reward.amount} 획득!");
                }
                else
                {
                    Debug.Log($"{reward.item.itemName}을(를) 넣을 공간이 없습니다.");
                }
            }
        }

        // 2. 아이템을 하나라도 받았다면 상자가 열린 것으로 처리
        if (atLeastOneReceived)
        {
            isOpened = true;
            if (animator != null)
            {
                animator.SetBool("IsOpened", true);
            }
        }
        Debug.Log("상자 열기 함수 호출됨!");
        if (animator == null) Debug.LogError("애니메이터를 찾을 수 없습니다!");
    }

    public string GetInteractText()
    {
        return isOpened ? "이미 비어있습니다." : "보물 상자 열기 (E)";
    }
}