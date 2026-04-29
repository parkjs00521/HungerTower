using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems; // 클릭 감지를 위해 필요

// IPointerClickHandler를 추가하면 우클릭을 감지할 수 있습니다.
public class SlotUI : MonoBehaviour, IPointerClickHandler
{
    public Image icon;
    public TextMeshProUGUI countText;
    public int slotIndex; // 이 슬롯이 몇 번째 슬롯인지 인덱스 저장

    // 인벤토리 UI에서 슬롯을 갱신할 때 호출합니다.
    public void SetItem(InventorySlot slot)
    {
        // 1. null 체크 (가장 흔한 에러 원인)
        if (slot == null || slot.item == null)
        {
            icon.enabled = false;
            countText.text = "";
        }
        else
        {
            icon.enabled = true;
            icon.sprite = slot.item.icon;
            // 2. countText가 null인지 확인하는 안전장치
            if (countText != null)
            {
                countText.text = slot.count > 1 ? slot.count.ToString() : "";
            }
        }
    }

    // 마우스 클릭 시 실행 (우클릭 아이템 사용)
    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Right)
        {
            UseItem();
        }
    }

    private void UseItem()
    {
        // 1. 매니저 싱글톤 체크
        if (InventoryManager.Instance == null)
        {
            Debug.LogError("InventoryManager 인스턴스를 찾을 수 없습니다!");
            return;
        }

        // 2. 해당 슬롯에 데이터가 있는지 체크
        if (!InventoryManager.Instance.slotDict.ContainsKey(slotIndex))
        {
            Debug.LogWarning($"슬롯 인덱스 {slotIndex}가 딕셔너리에 없습니다.");
            return;
        }

        InventorySlot data = InventoryManager.Instance.slotDict[slotIndex];

        // 3. 아이템 존재 여부 및 타입 체크
        if (data.item != null && data.item.itemType == ItemType.Food)
        {
            // 4. 플레이어 참조 체크 (Object.을 붙여서 유니티 내장 함수임을 명시)
            Player player = UnityEngine.Object.FindFirstObjectByType<Player>();
            
            if (player != null)
            {
                player.Eat(data.item.value);
                
                // 5. 아이템 감소
                InventoryManager.Instance.RemoveItem(slotIndex, 1);
                Debug.Log($"{data.item.itemName}을 사용했습니다.");
            }
            else
            {
                Debug.LogError("씬에 Player 태그를 가진 오브젝트가 없거나 Player 스크립트를 찾을 수 없습니다!");
            }
        }
    }
}