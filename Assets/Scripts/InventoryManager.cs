using UnityEngine;
using System.Collections.Generic;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance;
    public Dictionary<int, InventorySlot> slotDict = new Dictionary<int, InventorySlot>();
    public int slotCount = 27;

    void Awake()
    {
        if (Instance == null) { Instance = this; DontDestroyOnLoad(gameObject); }
        else { Destroy(gameObject); return; }

        for (int i = 0; i < slotCount; i++)
            slotDict.Add(i, new InventorySlot(null, 0));
    }

    public bool AddItem(ItemData item, int amount = 1)
    {
        // [체크] 아이템 데이터가 비어있으면 실행 안 함
        if (item == null) return false;

        // 1. 기존에 같은 아이템이 있는지 루프로 검사 (아이템 겹치기 로직)
        for (int i = 0; i < slotCount; i++)
        {
            // slotDict[i]의 타입을 SlotData(또는 수정하신 클래스명)로 맞추세요.
            InventorySlot slot = slotDict[i]; 
            
            // 아이템 종류가 같고, 현재 개수가 최대 중첩수(maxStack)보다 적다면
            if (slot.item == item && slot.count < item.maxStack)
            {
                slot.count += amount;
                
                if (ItemNotificationManager.Instance != null)
                {
                    ItemNotificationManager.Instance.ShowNotification(item.itemName);
                }
                UpdateUI();
                return true; // 성공하면 함수 종료
            }
        }

        // 2. 겹칠 칸이 없으면 빈 슬롯(item == null) 찾기
        for (int i = 0; i < slotCount; i++)
        {
            if (slotDict[i].item == null)
            {
                slotDict[i].item = item;
                slotDict[i].count = amount;
                if (ItemNotificationManager.Instance != null)
                {
                    ItemNotificationManager.Instance.ShowNotification(item.itemName);
                }
                UpdateUI();
                return true;
            }
        }

        // 3. 겹칠 수도 없고 빈칸도 없으면 실패
        Debug.Log("인벤토리가 가득 찼습니다.");
        return false;
    }

    public void RemoveItem(int index, int count)
    {
        if (slotDict.ContainsKey(index))
        {
            InventorySlot slot = slotDict[index];
            if (slot.item != null)
            {
                slot.count -= count;
                if (slot.count <= 0) { slot.item = null; slot.count = 0; }
                UpdateUI();
            }
        }
    }

    private void UpdateUI()
    {
        if (InventoryUI.Instance != null)
            InventoryUI.Instance.Refresh(); // 여기서 UI 슬롯들의 UpdateSlot을 호출하게 됨
    }
}