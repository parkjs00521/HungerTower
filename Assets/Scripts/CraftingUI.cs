using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CraftingUI : MonoBehaviour
{
    public static CraftingUI Instance;

    [Header("UI Elements")]
    [SerializeField] private GameObject craftingPanel;
    [SerializeField] private TextMeshProUGUI resultNameText;
    [SerializeField] private Button craftButton;

    [Header("Ingredient List")]
    [SerializeField] private GameObject ingredientPrefab; // 방금 만든 IngredientSlotUI 프리팹
    [SerializeField] private Transform ingredientParent; // 가로/세로 레이아웃 그룹이 붙은 부모

    private List<GameObject> activeIngredientIcons = new List<GameObject>();
    private RecipeData currentRecipe;
    public bool IsActive => craftingPanel != null && craftingPanel.activeSelf;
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
        }
    }

    public void RefreshUI()
    {
        if (currentRecipe == null) return;

        resultNameText.text = currentRecipe.resultItem.itemName;

        // 1. 기존에 생성된 재료 아이콘들 삭제
        foreach (GameObject obj in activeIngredientIcons) Destroy(obj);
        activeIngredientIcons.Clear();

        bool canCraft = true;

        // 2. 레시피의 각 재료마다 프리팹 생성 및 데이터 설정
        foreach (var ing in currentRecipe.ingredients)
        {
            int owned = GetOwnedCount(ing.item);
            if (owned < ing.amount) canCraft = false;

            GameObject go = Instantiate(ingredientPrefab, ingredientParent);
            activeIngredientIcons.Add(go);

            IngredientSlotUI slot = go.GetComponent<IngredientSlotUI>();
            slot.SetIngredient(ing.item, ing.amount, owned);
        }

        craftButton.interactable = canCraft;
    }

    private int GetOwnedCount(ItemData item)
    {
        int count = 0;
        foreach (var slot in InventoryManager.Instance.slotDict.Values)
        {
            if (slot.item == item) count += slot.count;
        }
        return count;
    }

    public void OnCraftButtonClick()
    {
        CraftingTable.PerformCraft(currentRecipe);
        RefreshUI();
    }
    public void ToggleCraftingWindow(RecipeData recipe)
    {
        // 만약 창이 이미 켜져 있고, 보던 레시피와 같다면 닫기
        if (IsActive && currentRecipe == recipe)
        {
            CloseUI();
        }
        else
        {
            // 창이 꺼져 있거나, 다른 레시피의 제작대를 클릭했다면 열기
            OpenCraftingSubWindow(recipe);
        }
    }
    public void OpenCraftingSubWindow(RecipeData recipe)
    {
        currentRecipe = recipe;
        craftingPanel.SetActive(true);
        SetPlayerControl(false);
        RefreshUI();
    }

    public void CloseUI()
    {
        craftingPanel.SetActive(false);
        currentRecipe = null; // 레시피 초기화
        SetPlayerControl(true);
    }

    private void SetPlayerControl(bool state)
    {
        PlayerController player = FindFirstObjectByType<PlayerController>();
        PlayerMeleeAttack playerAttack = FindFirstObjectByType<PlayerMeleeAttack>();
        if (player != null) player.canControl = state;
        if (playerAttack != null) playerAttack.canAttack = state;
    }
}