using UnityEngine;
using System.Collections.Generic;

public class InventoryUI : MonoBehaviour
{
    public static InventoryUI Instance;

    [Header("References")]
    [SerializeField] private GameObject slotPrefab;   // 슬롯 프리팹 (SlotUI 컴포넌트 포함)
    [SerializeField] private Transform slotParent;    // Grid Layout Group이 붙어있는 부모 오브젝트
    [SerializeField] private GameObject inventoryParent;

    public bool IsOpen => inventoryParent.activeSelf;

    private List<SlotUI> uiSlots = new List<SlotUI>();

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(transform.root.gameObject); 
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    void Start()
    {
        InitSlots();
        Refresh();
    }
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Tab))
        {
            ToggleInventory();
        }
    }
    public void ToggleInventory()
    {        
        PlayerController player = FindFirstObjectByType<PlayerController>();
        if (player != null && !player.canControl && !IsOpen) return; 

        bool isActive = !inventoryParent.activeSelf;
        inventoryParent.SetActive(isActive);

        if (isActive && CraftingUI.Instance != null && CraftingUI.Instance.IsActive)
        {
            CraftingUI.Instance.CloseUI();
        }

        // inventoryParent.gameObject.SetActive(isActive);

        if (player != null)
        {
            player.canControl = !isActive;
            PlayerMeleeAttack playerAttack = FindFirstObjectByType<PlayerMeleeAttack>();
            if (playerAttack != null) playerAttack.canAttack = !isActive;
        }

        if (isActive) Refresh();
    }
    private void InitSlots()
    {
        foreach (Transform child in slotParent)
        {
            Destroy(child.gameObject);
        }
        uiSlots.Clear();

        for (int i = 0; i < InventoryManager.Instance.slotCount; i++)
        {
            GameObject go = Instantiate(slotPrefab, slotParent);
            SlotUI slotUI = go.GetComponent<SlotUI>();
            if (slotUI != null)
            {
                slotUI.slotIndex = i; 
                uiSlots.Add(slotUI);
            }
        }
    }

    public void Refresh()
    {
        if (InventoryManager.Instance == null) return;
        
        for (int i = 0; i < uiSlots.Count; i++)
        {
            if (InventoryManager.Instance.slotDict.ContainsKey(i))
            {
                uiSlots[i].SetItem(InventoryManager.Instance.slotDict[i]);
            }
        }
    }
}