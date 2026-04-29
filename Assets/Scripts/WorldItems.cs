using UnityEngine;
using System.Collections;

public class WorldItems : MonoBehaviour, IInteraction
{
    [Header("Item Settings")]
    [SerializeField] private ItemData itemData;
    [SerializeField] private int amount = 1;
    [SerializeField] private float respawnTime = 120f; // 2분 (120초)

    private SpriteRenderer spriteRenderer;
    private Collider2D itemCollider;
    private bool isPickedUp = false;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        itemCollider = GetComponent<Collider2D>();
    }

    public void Interact()
    {
        if (isPickedUp) return;

        // 1. 인벤토리에 추가 시도
        if (InventoryManager.Instance.AddItem(itemData, amount))
        {
            Debug.Log($"{itemData.itemName}을(를) 주웠습니다.");
            StartCoroutine(PickupAndRespawnRoutine());
        }
        else
        {
            Debug.Log("인벤토리가 가득 찼습니다.");
        }
    }

    private IEnumerator PickupAndRespawnRoutine()
    {
        // 2. 획득 상태로 변경 및 시각적으로 숨기기
        isPickedUp = true;
        ToggleItem(false);

        Debug.Log($"{itemData.itemName} 리스폰 대기 시작 (2분)");

        // 3. 120초(2분) 대기
        yield return new WaitForSeconds(respawnTime);

        // 4. 아이템 다시 활성화
        isPickedUp = false;
        ToggleItem(true);
        Debug.Log($"{itemData.itemName}이(가) 리스폰되었습니다.");
    }

    private void ToggleItem(bool state)
    {
        // 오브젝트 자체를 SetActive(false)하면 코루틴이 멈추므로 컴포넌트만 끕니다.
        if (spriteRenderer != null) spriteRenderer.enabled = state;
        if (itemCollider != null) itemCollider.enabled = state;
    }

    public string GetInteractText()
    {
        if (isPickedUp) return "";
        return $"{itemData.itemName} 줍기 (E)";
    }
}